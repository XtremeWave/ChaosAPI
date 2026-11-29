using ChaosAPI.Events;
using ChaosAPI.Events.Vanilla.Player;
using HarmonyLib;

namespace ChaosAPI.Patches.Events;

[HarmonyPatch(typeof(HideAndSeekManager))]
public static class HnsFinishTaskPatch
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(HideAndSeekManager.FinishTask))]
    public static void FinishTaskPostfix(HideAndSeekManager __instance, PlayerTask task)
    {
        var completeTaskEvent = new CompleteHnsTaskEvent(__instance, task.Owner, task);
        completeTaskEvent.InvokeEvent();
    }
}
