using ChaosAPI.Events;
using ChaosAPI.Events.Vanilla.Gameplay;

namespace ChaosAPI.Roles.SubRoles;

/// <summary>
/// Captures each player's main-role team the moment their role is actually set.
/// </summary>
/// <remarks>
/// The capture cannot live in the <c>SelectRoles</c> postfix: on clients that postfix can run before the
/// <c>RpcSetRole</c> packets arrive, which would record a confidently wrong team. <see cref="SetRoleEvent"/>
/// fires once per player on every client, right after the role is applied.
/// </remarks>
[RegisterEventContainer]
internal static class SubRoleEventHandlers
{
    /// <summary>
    /// Stores the team of the newly assigned role.
    /// </summary>
    /// <param name="event">The role assignment event.</param>
    [RegisterEvent]
    public static void OnSetRole(SetRoleEvent @event)
    {
        var player = @event.Player;

        if (player == null || player.Data == null || RoleManager.IsGhostRole(@event.Role))
        {
            return;
        }

        if (player.TryGetRoleSlots(out var slots) && slots != null)
        {
            slots.CaptureMainRole();
        }
    }
}
