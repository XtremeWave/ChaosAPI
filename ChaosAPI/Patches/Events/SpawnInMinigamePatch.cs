/*
using HarmonyLib;
using ChaosAPI.Events;
using ChaosAPI.Events.Vanilla.Gameplay;

namespace ChaosAPI.Patches.Events;

[HarmonyPatch(typeof(SpawnInMinigame), nameof(SpawnInMinigame.Close))]
internal static class SpawnInMinigamePatch
{
    public static void Postfix()
    {
        var @event = new BeforeRoundStartEvent(false);
        ChaosEventManager.InvokeEvent(@event);

        if (@event.IsCancelled) return;

        var @event2 = new RoundStartEvent(false);
        ChaosEventManager.InvokeEvent(@event2);
    }
}
*/
