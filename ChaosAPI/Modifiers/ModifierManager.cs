using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization;
using ChaosAPI.Modifiers.Types;
using ChaosAPI.PluginLoading;
using ChaosAPI.Roles;
using ChaosAPI.Roles.SubRoles;
using ChaosAPI.Translation;
using ChaosAPI.Utilities;
using Reactor.Utilities.Extensions;
using Random = System.Random;

namespace ChaosAPI.Modifiers;

/// <summary>
/// The manager for handling <see cref="BaseModifier"/>s.
/// </summary>
public static class ModifierManager
{
    /// <summary>
    /// Gets or sets a value indicating whether <see cref="BaseModifier"/>s should be assigned to players.
    /// </summary>
    public static bool ChaosAssignsModifiers { get; set; } = true;

    /// <summary>
    /// Gets the list of all registered <see cref="BaseModifier"/>s.
    /// </summary>
    public static IReadOnlyList<BaseModifier> Modifiers { get; private set; } = [];

    internal static List<BaseModifier> InternalModifiers { get; } = [];

    private static readonly Dictionary<uint, Type> IdToTypeModifierMap = [];
    private static readonly Dictionary<Type, uint> TypeToIdModifierMap = [];

    private static uint _nextTypeId;

    private static uint GetNextTypeId()
    {
        _nextTypeId++;
        return _nextTypeId;
    }

    /// <summary>
    /// Gets the modifier type from the type id.
    /// </summary>
    /// <param name="id">The ID.</param>
    /// <returns>The Type of the modifier.</returns>
    public static Type? GetModifierType(uint id)
    {
        return IdToTypeModifierMap.GetValueOrDefault(id);
    }

    /// <summary>
    /// Gets the modifier id from the type.
    /// </summary>
    /// <param name="type">The Type.</param>
    /// <returns>The ID of the modifier.</returns>
    public static uint? GetModifierTypeId(Type type)
    {
        return !TypeToIdModifierMap.TryGetValue(type, out var id) ? null : id;
    }

    internal static void RegisterAllModifiers()
    {
        Modifiers = new ReadOnlyCollection<BaseModifier>(InternalModifiers);
    }

    internal static bool RegisterModifier(Type type, in ChaosPluginManager.RegistrationContext context)
    {
        if (!typeof(BaseModifier).IsAssignableFrom(type))
        {
            return false;
        }

        // Abstract types and open generics look like modifiers to IsAssignableFrom, but they can never be
        // instantiated. Registering them used to leave a permanent entry that threw on every assignment.
        if (type.IsAbstract || type.ContainsGenericParameters)
        {
            Warning($"Skipping modifier {type.Name}: abstract types and open generics cannot be instantiated.");
            return true;
        }

        var ctor = type.GetConstructor(Type.EmptyTypes);

        // Validation happens before the id and the registry entries are written, so a rejected type
        // leaves no trace in the public lists.
        if (ctor == null && typeof(GameModifier).IsAssignableFrom(type))
        {
            Error($"Game Modifier {type.FullName} does not have a parameterless constructor!");
            return true;
        }

        BaseModifier modifier;
        try
        {
            // Non-game modifiers are only used as metadata holders, so an uninitialised instance is
            // acceptable when no parameterless constructor exists.
            modifier = ctor != null
                ? (BaseModifier)Activator.CreateInstance(type)!
                : (BaseModifier)FormatterServices.GetUninitializedObject(type);
        }
        catch (Exception e)
        {
            Error($"Failed to create modifier {type.FullName}: {e}");
            return true;
        }

        var id = GetNextTypeId();
        IdToTypeModifierMap.Add(id, type);
        TypeToIdModifierMap.Add(type, id);

        context.PluginInfo.InternalModifiers.Add(modifier);
        InternalModifiers.Add(modifier);

        return true;
    }

    /// <summary>
    /// Assigns modifiers to players. ONLY CALL THIS METHOD IF YOU KNOW WHAT YOU ARE DOING.
    /// </summary>
    /// <param name="plrs">The players to assign modifiers to.</param>
    public static void AssignModifiers(List<PlayerControl> plrs)
    {
        var rand = new Random();

        // Built element by element: a single misbehaving mod must not abort assignment for everyone
        // else in the round.
        var candidates = new List<GameModifier>();

        foreach (var type in IdToTypeModifierMap.Values.Where(x => x.IsAssignableTo(typeof(GameModifier))))
        {
            try
            {
                if (Activator.CreateInstance(type) is not GameModifier instance)
                {
                    continue;
                }

                if (instance.GetAmountPerGame() <= 0 || instance.GetAssignmentChance() <= 0)
                {
                    continue;
                }

                candidates.Add(instance);
            }
            catch (Exception e)
            {
                Error($"Failed to prepare modifier {type.Name}: {e}");
            }
        }

        var modifiers = candidates
            .Shuffle()
            .OrderByDescending(SafePriority)
            .ToArray();

        foreach (var modifier in modifiers)
        {
            try
            {
                AssignModifier(modifier, plrs, rand);
            }
            catch (Exception e)
            {
                Error($"Failed to assign modifier {modifier.GetType().Name}: {e}");
            }
        }
    }

    private static int SafePriority(GameModifier modifier)
    {
        try
        {
            return modifier.Priority();
        }
        catch (Exception e)
        {
            // int.MinValue, not 0: returning 0 would silently promote a broken modifier to the middle of
            // the ordering, changing who gets what. Lowest ordering keeps it last instead.
            Error($"Priority of {modifier.GetType().Name} threw: {e}");
            return int.MinValue;
        }
    }

    private static void AssignModifier(GameModifier modifier, List<PlayerControl> plrs, Random rand)
    {
        var assignments = modifier.GetAmountPerGame();

        var validPlayers = plrs.Where(x => IsGameModifierValid(x, modifier, modifier.TypeId)).ToList();
        if (validPlayers.Count == 0)
        {
            if (ChaosApiPlugin.IsDevBuild)
            {
                Warning($"No valid players for modifier {modifier.ModifierName.Translate()}");
            }

            return;
        }

        assignments = Math.Min(assignments, validPlayers.Count);
        var availablePlayers = new List<PlayerControl>(validPlayers);

        for (var i = 0; i < assignments; i++)
        {
            var chance = Math.Clamp(modifier.GetAssignmentChance(), 0, 100);
            if (rand.Next(100) >= chance)
            {
                continue;
            }

            var candidates = availablePlayers
                .Where(x => IsGameModifierPostCheck(x, modifier, modifier.TypeId))
                .ToList();

            if (candidates.Count == 0)
            {
                if (ChaosApiPlugin.IsDevBuild)
                {
                    Warning(
                        $"No available players for modifier {modifier.ModifierName.Translate()} at assignment {i + 1}");
                }

                break;
            }

            var plr = candidates.Random();
            if (plr == null)
            {
                if (ChaosApiPlugin.IsDevBuild)
                {
                    Warning($"Valid player for modifier {modifier.ModifierName.Translate()} disappeared");
                }

                continue;
            }

            plr.RpcAddModifier(modifier.TypeId);
            availablePlayers.Remove(plr);
        }
    }

    /// <summary>
    /// Checks whether a modifier may be given to a player, before assignment.
    /// </summary>
    /// <param name="player">The player to test.</param>
    /// <param name="modifier">The modifier to test.</param>
    /// <param name="modifierId">The modifier's type id.</param>
    /// <returns><see langword="true"/> when the modifier may be assigned.</returns>
    /// <remarks>
    /// Public so mods that hand out modifiers themselves share this exact implementation. Calling
    /// <see cref="RpcAddModifier"/> directly without this check bypasses factions, sub-role vetoes and
    /// per-mod hooks.
    /// </remarks>
    public static bool IsGameModifierValid(PlayerControl player, GameModifier modifier, uint modifierId)
    {
        var data = player == null ? null : player.Data;
        if (data == null)
        {
            return false;
        }

        // HasModifier goes through GetModifierComponent, which throws when the component is missing
        // (ModifierComponent destroys itself if it cannot find its PlayerControl). A throw here would
        // abort assignment for this modifier and everybody in the round, so reject instead.
        if (!player.TryGetComponent<ModifierComponent>(out var components) || components == null)
        {
            if (ChaosApiPlugin.IsDevBuild)
            {
                Warning($"Player {player.PlayerId} has no ModifierComponent; skipping modifier checks.");
            }

            return false;
        }

        if (components.HasModifier(modifierId))
        {
            return false;
        }
        var roleOk = SafeHook(() => modifier.IsModifierValidOn(data.Role), "IsModifierValidOn", modifier, player);
        var playerOk = SafeHook(() => modifier.IsModifierValidOnPlayer(player), "IsModifierValidOnPlayer", modifier, player);
        var spawnOk = SafeHook(modifier.CanSpawnOnCurrentMode, "CanSpawnOnCurrentMode", modifier, player);
        var allowed = IsModifierAllowedOnPlayer(player, modifier);

        return roleOk && playerOk && spawnOk && allowed;
    }

    /// <summary>
    /// Checks whether a modifier may still be given to a player, after the pre-check.
    /// </summary>
    /// <param name="player">The player to test.</param>
    /// <param name="modifier">The modifier to test.</param>
    /// <param name="modifierId">The modifier's type id.</param>
    /// <returns><see langword="true"/> when the modifier may be assigned.</returns>
    public static bool IsGameModifierPostCheck(PlayerControl player, GameModifier modifier, uint modifierId)
    {
        var data = player == null ? null : player.Data;
        if (data == null)
        {
            return false;
        }

        if (!player.TryGetComponent<ModifierComponent>(out var components) || components == null)
        {
            return false;
        }

        if (components.HasModifier(modifierId))
        {
            return false;
        }

        var roleOk = SafeHook(() => modifier.IsModifierValidOnPostCheck(data.Role), "IsModifierValidOnPostCheck", modifier, player);
        var playerOk = SafeHook(() => modifier.IsModifierValidOnPlayerPostCheck(player), "IsModifierValidOnPlayerPostCheck", modifier, player);
        var allowed = IsModifierAllowedOnPlayer(player, modifier);

        return roleOk && playerOk && allowed;
    }

    private static bool IsModifierAllowedOnPlayer(PlayerControl player, GameModifier modifier)
    {
        // Faction filtering lives here, not in a GameModifier hook: a mod overriding the hook with
        // "return true" would otherwise be able to bypass it.
        if (!FactionUtils.Matches(modifier.Faction, player))
        {
            return false;
        }

        var data = player.Data;

        if (data?.Role is ICustomRole mainRole &&
            !SafeHook(() => mainRole.IsModifierApplicable(modifier), "main role IsModifierApplicable", modifier, player))
        {
            return false;
        }

        if (player.TryGetRoleSlots(out var slots) && slots?.SubRole is { } subRole &&
            !SafeHook(() => subRole.IsModifierApplicable(modifier), "sub-role IsModifierApplicable", modifier, player))
        {
            return false;
        }

        return true;
    }

    private static bool SafeHook(Func<bool> hook, string what, GameModifier modifier, PlayerControl player)
    {
        try
        {
            return hook();
        }
        catch (Exception e)
        {
            Error($"{what} threw for modifier {modifier.GetType().Name} on player {player?.PlayerId}: {e}");
            return false;
        }
    }
}
