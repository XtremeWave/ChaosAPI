using System;
using MiraAPI.Roles;
using MiraAPI.Roles.SubRoles;

namespace MiraAPI.Utilities;

/// <summary>
/// Helpers for resolving a player's main-role team and matching it against a <see cref="RoleFaction"/>.
/// </summary>
public static class FactionUtils
{
    /// <summary>
    /// Resolves the team of the player's main role, or the crewmate team when it cannot be determined.
    /// </summary>
    /// <param name="player">The player to inspect.</param>
    /// <returns>The resolved team.</returns>
    /// <remarks>
    /// The name carries the "or default" on purpose: a player without a role silently reports the
    /// crewmate team. Anything that must not guess should use <see cref="TryGetMainTeam"/> or
    /// <see cref="Matches(RoleFaction, PlayerControl)"/>.
    /// </remarks>
    public static ModdedRoleTeams GetMainTeamOrDefault(PlayerControl? player)
    {
        return TryGetMainTeam(player, out var team) ? team : ModdedRoleTeams.Crewmate;
    }

    /// <summary>
    /// Tries to resolve the team of the player's main role.
    /// </summary>
    /// <param name="player">The player to inspect.</param>
    /// <param name="team">The resolved team.</param>
    /// <returns><see langword="false"/> when the player has no role yet.</returns>
    public static bool TryGetMainTeam(PlayerControl? player, out ModdedRoleTeams team)
    {
        team = ModdedRoleTeams.Crewmate;

        var data = player?.Data;
        var role = data?.Role;

        if (role == null)
        {
            return false;
        }

        team = role is ICustomRole customRole
            ? customRole.Team
            : role.TeamType is RoleTeamTypes.Impostor
                ? ModdedRoleTeams.Impostor
                : ModdedRoleTeams.Crewmate;

        return true;
    }

    /// <summary>
    /// Checks whether a faction filter accepts the given main-role team.
    /// </summary>
    /// <param name="faction">The faction filter declared by a secondary role or an add-on.</param>
    /// <param name="mainTeam">The team returned by <see cref="GetMainTeam"/>.</param>
    /// <returns><see langword="true"/> if the filter accepts the team.</returns>
    public static bool Matches(RoleFaction faction, ModdedRoleTeams mainTeam)
    {
        return faction switch
        {
            RoleFaction.Crewmate => mainTeam is ModdedRoleTeams.Crewmate,
            RoleFaction.Impostor => mainTeam is ModdedRoleTeams.Impostor,
            RoleFaction.NeutralOnly => mainTeam is ModdedRoleTeams.Custom,
            _ => true,
        };
    }

    /// <summary>
    /// Checks whether a faction filter accepts the given player.
    /// </summary>
    /// <param name="faction">The faction filter declared by a secondary role or an add-on.</param>
    /// <param name="player">The player to test.</param>
    /// <returns><see langword="true"/> if the filter accepts the player.</returns>
    public static bool Matches(RoleFaction faction, PlayerControl? player)
    {
        if (faction is RoleFaction.Universal)
        {
            return true;
        }

        if (player == null)
        {
            return false;
        }

        // Prefer the value captured when the role was assigned. Reading Data.Role live is wrong once the
        // player dies: the ghost role reports the crewmate team, so a dead impostor would be treated as a
        // crewmate. The live read is only a fallback for players without a slots component.
        if (player.TryGetRoleSlots(out var slots) && slots != null)
        {
            return slots.MainTeamKnown && Matches(faction, slots.MainTeam);
        }

        return TryGetMainTeam(player, out var team) && Matches(faction, team);
    }

    /// <summary>
    /// Determines whether a secondary role may be given to a player.
    /// </summary>
    /// <param name="subRole">The secondary role being assigned.</param>
    /// <param name="player">The candidate player.</param>
    /// <returns><see langword="true"/> when the secondary role is allowed on this player.</returns>
    /// <remarks>
    /// Two independent filters: the coarse <see cref="ISubRole.Faction"/>, and the optional
    /// <see cref="ISubRole.RequiredMainGroup"/> which narrows it to one main-role group (for example a
    /// secondary role that only neutral killers may receive).
    /// </remarks>
    public static bool IsSubRoleEligible(ISubRole subRole, PlayerControl? player)
    {
        if (!Matches(subRole.Faction, player))
        {
            return false;
        }

        if (subRole.RequiredMainGroup is not { } required)
        {
            return true;
        }

        if (player?.Data?.Role is not ICustomRole main)
        {
            return false;
        }

        return string.Equals(main.RoleOptionsGroup.Name, required.Name, StringComparison.Ordinal);
    }
}
