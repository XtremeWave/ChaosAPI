using ChaosAPI.Events;
using ChaosAPI.Events.Vanilla.Map;
using HarmonyLib;

namespace ChaosAPI.Patches.Events;

/// <summary>
/// Used for patching sabotage/system related <see cref="ChaosEvent"/>s.
/// </summary>
[HarmonyPatch]
public static class SabotageEventPatches
{
    [HarmonyPrefix]
    [HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.RpcUpdateSystem), typeof(SystemTypes), typeof(byte))]
    public static bool ShipStatusUpdateSystemPrefix(SystemTypes systemType, byte amount)
    {
        var @event = new UpdateSystemEvent(systemType, PlayerControl.LocalPlayer, amount);
        @event.InvokeEvent();
        return !@event.IsCancelled;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.RpcCloseDoorsOfType))]
    public static bool ShipStatusCloseDoorsOfTypePrefix(SystemTypes type)
    {
        var @event = new CloseDoorsEvent(type);
        @event.InvokeEvent();
        return !@event.IsCancelled;
    }
}
