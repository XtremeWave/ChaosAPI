using System.Collections.Generic;

namespace ChaosAPI.Roles.SubRoles;

/// <summary>
/// Helpers for reaching a player's <see cref="PlayerRoleSlots"/> component.
/// </summary>
public static class SubRoleExtensions
{
    /// <summary>
    /// Gets the cached <see cref="PlayerRoleSlots"/> of every spawned player.
    /// </summary>
    public static Dictionary<PlayerControl, PlayerRoleSlots> SubRoleComponents { get; } = [];

    /// <summary>
    /// Tries to get the secondary-role slot component of a player.
    /// </summary>
    /// <param name="player">The player to look up.</param>
    /// <param name="slots">The component, when found.</param>
    /// <returns>
    /// <see langword="true"/> when the component exists. Secondary roles are optional, so a missing
    /// component is a normal outcome and must not throw.
    /// </returns>
    public static bool TryGetRoleSlots(this PlayerControl? player, out PlayerRoleSlots? slots)
    {
        slots = null;

        if (player == null || !SubRoleComponents.TryGetValue(player, out var component))
        {
            return false;
        }

        slots = component;
        return true;
    }

    /// <summary>
    /// Checks whether a player holds, or is about to receive, a secondary role.
    /// </summary>
    /// <param name="player">The player to check.</param>
    /// <returns><see langword="true"/> when a secondary role is present.</returns>
    public static bool HasSubRole(this PlayerControl? player)
    {
        return player.TryGetRoleSlots(out var slots) && slots != null && slots.HasSubRole;
    }
}
