using ChaosAPI.GameOptions;
using ChaosAPI.Roles;
using Hazel;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;

namespace ChaosAPI.Networking;

internal readonly struct ChaosOptionNetData(bool showNotif, NetData[] data)
{
    public bool ShouldShowNotifications => showNotif;
    public NetData[] Data => data;
}

// METHOD RPC DOESN'T WORK WITH THE ARRAYS AND STUFF SO THIS IS HOW WE WILL DO IT FOR NOW
internal abstract class SyncOptionsRpc(ChaosApiPlugin plugin, uint id) : PlayerCustomRpc<ChaosApiPlugin, ChaosOptionNetData>(plugin, id)
{
    public override RpcLocalHandling LocalHandling => RpcLocalHandling.None;

    public override void Write(MessageWriter writer, ChaosOptionNetData data)
    {
        var info = data.Data;
        writer.Write(data.ShouldShowNotifications);
        writer.WritePacked((uint)info.Length);
        foreach (var netData in info)
        {
            writer.WritePacked(netData.Id);
            writer.WriteBytesAndSize(netData.Data);
        }
    }

    public override ChaosOptionNetData Read(MessageReader reader)
    {
        var shouldShowNotif = reader.ReadBoolean();
        var length = reader.ReadPackedUInt32();
        var data = new NetData[length];
        for (var i = 0; i < length; i++)
        {
            var dataId = reader.ReadPackedUInt32();
            var bytes = reader.ReadBytesAndSize();
            data[i] = new NetData(dataId, bytes);
        }

        return new ChaosOptionNetData(shouldShowNotif, data);
    }
}

[RegisterCustomRpc((uint)ChaosRpc.SyncGameOptions)]
#pragma warning disable SA1515 // Single-line comment should be preceded by blank line (Justification: ReSharper suppression.)
// ReSharper disable once ClassNeverInstantiated.Global (Justification: Instantiated by Reactor.)
internal sealed class SyncGameOptionsRpc(ChaosApiPlugin plugin, uint id) : SyncOptionsRpc(plugin, id)
#pragma warning restore SA1515 // Single-line comment should be preceded by blank line
{
    public override void Handle(PlayerControl innerNetObject, ChaosOptionNetData data)
    {
        if (AmongUsClient.Instance.HostId == innerNetObject.OwnerId)
        {
            ModdedOptionsManager.HandleSyncOptions(data.ShouldShowNotifications, data.Data ?? []);
        }
    }
}

[RegisterCustomRpc((uint)ChaosRpc.SyncRoleOptions)]
#pragma warning disable SA1515 // Single-line comment should be preceded by blank line (Justification: ReSharper suppression.)
// ReSharper disable once ClassNeverInstantiated.Global (Justification: Instantiated by Reactor.)
internal sealed class SyncRoleOptionsRpc(ChaosApiPlugin plugin, uint id) : SyncOptionsRpc(plugin, id)
#pragma warning restore SA1515 // Single-line comment should be preceded by blank line
{
    public override void Handle(PlayerControl innerNetObject, ChaosOptionNetData data)
    {
        if (AmongUsClient.Instance.HostId == innerNetObject.OwnerId)
        {
            CustomRoleManager.HandleSyncRoleOptions(data.ShouldShowNotifications, data.Data ?? []);
        }
    }
}
