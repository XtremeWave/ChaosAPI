using Hazel;
using MiraAPI.Roles.SubRoles;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;

namespace MiraAPI.Networking.SubRoles;

/// <summary>
/// Remote procedure call for taking a secondary role away from a player.
/// </summary>
/// <param name="plugin">Mira plugin.</param>
/// <param name="id">RPC ID.</param>
[RegisterCustomRpc((uint)MiraRpc.RemoveSubRole)]
#pragma warning disable SA1515 // Single-line comment should be preceded by blank line (Justification: ReSharper suppression.)
// ReSharper disable once ClassNeverInstantiated.Global (Justification: Instantiated by Reactor.)
public class RemoveSubRoleRpc(MiraApiPlugin plugin, uint id) : PlayerCustomRpc<MiraApiPlugin, SubRoleData>(plugin, id)
#pragma warning restore SA1515 // Single-line comment should be preceded by blank line
{
    /// <inheritdoc />
    public override RpcLocalHandling LocalHandling => RpcLocalHandling.Before;

    /// <summary>
    /// Sends the RPC.
    /// </summary>
    /// <param name="player">The player losing the secondary role.</param>
    /// <param name="targetClientId">The client to send to, or a negative value to broadcast to everyone.</param>
    public static void Send(PlayerControl player, int targetClientId)
    {
        var data = new SubRoleData(string.Empty);

        if (targetClientId < 0)
        {
            Rpc<RemoveSubRoleRpc>.Instance.Send(player, data, true);
            return;
        }

        Rpc<RemoveSubRoleRpc>.Instance.SendTo(player, targetClientId, data);
    }

    /// <inheritdoc />
    public override void Write(MessageWriter writer, SubRoleData data)
    {
        writer.Write(data.Id);
    }

    /// <inheritdoc />
    public override SubRoleData Read(MessageReader reader)
    {
        return new SubRoleData(reader.ReadString());
    }

    /// <inheritdoc />
    public override void Handle(PlayerControl innerNetObject, SubRoleData data)
    {
        if (innerNetObject.TryGetRoleSlots(out var slots) && slots != null)
        {
            slots.QueueRemove();
        }
    }
}
