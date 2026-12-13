using System;
using System.Collections.Generic;
using System.Linq;
using MiraAPI.GameOptions;
using MiraAPI.PluginLoading;
using MiraAPI.Utilities;

namespace MiraAPI.Roles.SubRoles;

/// <summary>
/// Registry and assigner for secondary roles.
/// </summary>
/// <remarks>
/// Secondary roles are identified over the network by <c>pluginGuid:typeFullName</c> rather than by a
/// numeric id on purpose: numeric ids depend on assembly reflection order and mod load order, which is
/// not guaranteed to match between host and client.
/// </remarks>
public static class SecondaryRoleManager
{
    private static readonly Dictionary<string, Type> IdToType = [];
    private static readonly Dictionary<Type, string> TypeToId = [];
    private static readonly Dictionary<Type, MiraPluginInfo> ParentMods = [];
    private static readonly Dictionary<Type, ISubRole> Prototypes = [];
    private static readonly HashSet<Type> _warnedNoSettings = [];

    /// <summary>
    /// Gets every registered secondary role type.
    /// </summary>
    public static IReadOnlyCollection<Type> RegisteredTypes => TypeToId.Keys;

    /// <summary>
    /// Gets the network id of a secondary role type.
    /// </summary>
    /// <param name="type">The secondary role type.</param>
    /// <returns>The id, or an empty string when the type is not registered.</returns>
    public static string GetId(Type type)
    {
        return TypeToId.GetValueOrDefault(type) ?? string.Empty;
    }

    /// <summary>
    /// Resolves a secondary role type from its network id.
    /// </summary>
    /// <param name="id">The network id.</param>
    /// <returns>The type, or <see langword="null"/> when unknown.</returns>
    public static Type? GetType(string id)
    {
        return IdToType.GetValueOrDefault(id);
    }

    /// <summary>
    /// Gets the plugin that registered a secondary role.
    /// </summary>
    /// <param name="type">The secondary role type.</param>
    /// <returns>The owning plugin, or <see langword="null"/>.</returns>
    public static MiraPluginInfo? GetParentMod(Type type)
    {
        return ParentMods.GetValueOrDefault(type);
    }

    /// <summary>
    /// Gets the faction declared by a secondary role type.
    /// </summary>
    /// <param name="type">The secondary role type.</param>
    /// <returns>The declared faction, defaulting to <see cref="RoleFaction.Universal"/>.</returns>
    public static RoleFaction GetFaction(Type type)
    {
        return Prototypes.TryGetValue(type, out var prototype) ? prototype.Faction : RoleFaction.Universal;
    }

    /// <summary>
    /// Gets the role options group declared by a secondary role type.
    /// </summary>
    /// <param name="type">The secondary role type.</param>
    /// <returns>The declared group, or <see langword="null"/> when the role uses its faction's default.</returns>
    public static RoleOptionsGroup? GetGroup(Type type)
    {
        return Prototypes.TryGetValue(type, out var prototype) ? prototype.Group : null;
    }

    /// <summary>
    /// Finds the option group holding a secondary role's amount and chance.
    /// </summary>
    /// <param name="type">The secondary role type.</param>
    /// <returns>The settings, or <see langword="null"/> when the mod declared no group.</returns>
    public static ISubRoleAssignmentSettings? GetSettings(Type type)
    {
        // No caching: option groups are registered over time, so a cached snapshot taken before a group
        // registers would stay permanently stale. The list is tiny and this is not a hot path.
        return MiraPluginManager.Instance.RegisteredPlugins
            .SelectMany(plugin => plugin.InternalOptionGroups)
            .OfType<ISubRoleAssignmentSettings>()
            .FirstOrDefault(x => x is AbstractOptionGroup group && group.OptionableType == type);
    }

    internal static void RegisterSubRole(Type type, in MiraPluginManager.RegistrationContext context)
    {
        if (!typeof(ISubRole).IsAssignableFrom(type) || TypeToId.ContainsKey(type))
        {
            return;
        }

        if (type.IsAbstract || type.ContainsGenericParameters)
        {
            Warning($"Skipping secondary role {type.Name}: abstract types and open generics cannot be instantiated.");
            return;
        }

        if (type.GetConstructor(Type.EmptyTypes) == null)
        {
            Error($"Secondary role {type.Name} needs a public parameterless constructor so it can be created from a network payload.");
            return;
        }

        var id = $"{context.PluginInfo.PluginId}:{type.FullName}";

        try
        {
            var prototype = (ISubRole)Activator.CreateInstance(type)!;
            Prototypes[type] = prototype;
            ParentMods[type] = context.PluginInfo;
            IdToType[id] = type;
            TypeToId[type] = id;
        }
        catch (Exception e)
        {
            Error($"Failed to register secondary role {type.Name}: {e}");
        }
    }

    /// <summary>
    /// Assigns secondary roles for the current round. Host only.
    /// </summary>
    /// <param name="players">The players taking part in the round.</param>
    internal static void AssignSubRoles(List<PlayerControl> players)
    {
        if (Prototypes.Count == 0 || players.Count == 0)
        {
            return;
        }

        var rand = new Random();

        var candidates = new List<(Type Type, ISubRole Instance)>();
        foreach (var (type, prototype) in Prototypes)
        {
            try
            {
                if (prototype.GetAmountPerGame() <= 0 || prototype.GetAssignmentChance() <= 0)
                {
                    // Checked here rather than at registration time: option groups register after the
                    // type scan, so an early check would always report a false negative.
                    if (GetSettings(type) == null && _warnedNoSettings.Add(type))
                    {
                        Warning($"Secondary role {type.Name} declares no AbstractSubRoleOptionGroup, so its amount and chance are always zero and it will never be assigned.");
                    }

                    continue;
                }

                candidates.Add((type, (ISubRole)Activator.CreateInstance(type)!));
            }
            catch (Exception e)
            {
                Error($"Failed to prepare secondary role {type.Name}: {e}");
            }
        }

        foreach (var (type, instance) in candidates.OrderByDescending(x => SafePriority(x.Instance)))
        {
            try
            {
                AssignOne(type, instance, players, rand);
            }
            catch (Exception e)
            {
                Error($"Failed to assign secondary role {type.Name}: {e}");
            }
        }
    }

    /// <summary>
    /// Sends every secondary role currently held to one client.
    /// </summary>
    /// <param name="target">The player that needs the current state.</param>
    internal static void SyncToPlayer(PlayerControl? target)
    {
        if (target == null)
        {
            return;
        }

        foreach (var player in PlayerControl.AllPlayerControls.ToArray())
        {
            if (!player.TryGetRoleSlots(out var slots) || slots?.SubRole == null)
            {
                continue;
            }

            var id = GetId(slots.SubRole.GetType());
            if (id.Length == 0)
            {
                continue;
            }

            Networking.SubRoles.AddSubRoleRpc.Send(player, id, target.OwnerId);
        }
    }

    private static int SafePriority(ISubRole role)
    {
        try
        {
            return role.Priority;
        }
        catch (Exception e)
        {
            Error($"Priority of {role.GetType().Name} threw: {e}");
            return 0;
        }
    }

    private static void AssignOne(Type type, ISubRole instance, List<PlayerControl> players, Random rand)
    {
        var valid = players
            .Where(p => p && p.Data != null && !p.Data.IsDead && !p.Data.Disconnected)
            .Where(p => !p.HasSubRole())
            .Where(p => FactionUtils.IsSubRoleEligible(instance, p))
            .ToList();

        if (valid.Count == 0)
        {
            return;
        }

        var slots = Math.Min(instance.GetAmountPerGame(), valid.Count);
        var chance = Math.Clamp(instance.GetAssignmentChance(), 0, 100);
        var id = GetId(type);

        for (var i = 0; i < slots && valid.Count > 0; i++)
        {
            if (rand.Next(100) >= chance)
            {
                continue;
            }

            var index = rand.Next(valid.Count);
            var target = valid[index];
            valid.RemoveAt(index);

            Networking.SubRoles.AddSubRoleRpc.Send(target, id, -1);
        }
    }
}
