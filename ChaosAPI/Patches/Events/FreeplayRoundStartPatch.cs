using System.Reflection;
using ChaosAPI.Events;
using ChaosAPI.Events.Vanilla.Gameplay;
using ChaosAPI.MeetingAbilities;
using ChaosAPI.Utilities;
using HarmonyLib;

namespace ChaosAPI.Patches.Events;

[HarmonyPatch]
public static class FreeplayRoundStartPatch
{
    public static MethodBase TargetMethod()
    {
        return Helpers.GetStateMachineMoveNext<TutorialManager>(nameof(TutorialManager.RunTutorial))!;
    }

    public static void Postfix(ref bool __result)
    {
        if (__result) return;
        MeetingButtonManager.OnGameStart();
        new RoundStartEvent(true).InvokeEvent();
    }
}
