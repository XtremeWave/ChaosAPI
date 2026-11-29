using ChaosAPI.Events;
using ChaosAPI.Events.Vanilla.Map;
using HarmonyLib;

namespace ChaosAPI.Patches.Events;

/// <summary>
/// Patch for <see cref="MapBehaviour"/> related <see cref="ChaosEvent"/>s.
/// </summary>
[HarmonyPatch]
public static class MapBehaviourPatches
{
    [HarmonyPrefix]
    [HarmonyPatch(typeof(MapBehaviour), nameof(MapBehaviour.ShowSabotageMap))]
    public static bool MapShowSabotagePatch(MapBehaviour __instance)
    {
        var @event = new PlayerOpenSabotageEvent(__instance);
        @event.InvokeEvent();
        return !@event.IsCancelled;
    }
}
