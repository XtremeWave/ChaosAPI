/*
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using ChaosAPI.Events;
using ChaosAPI.Events.Vanilla.Gameplay;

namespace ChaosAPI.Patches.Events;

[HarmonyPatch]
internal static class SubmergedSpawnGamePatch
{
    public static bool Prepare()
    {
        return ModCompatibility.SubmergedLoaded(out _);
    }

    public static IEnumerable<MethodBase> TargetMethods()
    {
        if (ModCompatibility.SubmergedLoaded(out var subAss) &&
            subAss.GetType("Submerged.SpawnIn.SubmarineSelectSpawn") is { } selectSpawn)
        {
            yield return AccessTools.Method(selectSpawn, "OnDestroy");
        }
    }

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
