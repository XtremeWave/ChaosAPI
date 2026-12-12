using System;
using ChaosAPI.Roles.SubRoles;
using Hazel;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;

namespace ChaosAPI.Networking.SubRoles;

/// <summary>
/// Remote procedure call for granting a secondary role.
/// </summary>
/// <param name="plugin">Chaos plugin.</param>
/// <param name="id">RPC ID.</param>
[RegisterCustomRpc((uint)ChaosRpc.AddSubRole)]
#pragma warning disable SA1515 // Single-line comment should be preceded by blank line (Justification: ReSharper suppression.)
// ReSharper disable once ClassNeverInstantiated.Global (Justification: Instantiated by Reactor.)
public class AddSubRoleRpc(ChaosApiPlugin plugin, uint id) : PlayerCustomRpc<ChaosApiPlugin, SubRoleData>(plugin, id)
#pragma warning restore SA1515 // Single-line comment should be preceded by blank line
{
    /// <inheritdoc />
    public override RpcLocalHandling LocalHandling => RpcLocalHandling.Before;

    /// <summary>
    /// Sends the RPC.
    /// </summary>
    /// <param name="player">The player receiving the secondary role.</param>
    /// <param name="id">The secondary role network id.</param>
    /// <param name="targetClientId">The client to send to, or a negative value to broadcast to everyone.</param>
    public static void Send(PlayerControl player, string id, int targetClientId)
    {
        var data = new SubRoleData(id);

        if (targetClientId < 0)
        {
            Rpc<AddSubRoleRpc>.Instance.Send(player, data, true);
            return;
        }

        Rpc<AddSubRoleRpc>.Instance.SendTo(player, targetClientId, data);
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
    /// <remarks>
    /// The sender is not validated: the mod list is required on all clients for roles to work at all, so
    /// a client that can send this RPC is already running the same mod set as the host.
    /// </remarks>
    public override void Handle(PlayerControl innerNetObject, SubRoleData data)
    {
        var type = SecondaryRoleManager.GetType(data.Id);
        if (type == null)
        {
            Error($"Received an unknown secondary role id '{data.Id}'. The mod providing it may be missing or outdated.");
            return;
        }

        if (!innerNetObject.TryGetRoleSlots(out var slots) || slots == null)
        {
            Error($"Player {innerNetObject.PlayerId} has no role slots component; cannot grant {data.Id}.");
            return;
        }

        slots.QueueAdd((ISubRole)Activator.CreateInstance(type)!);
    }
}
