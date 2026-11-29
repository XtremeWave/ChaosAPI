using System.Reflection;
using ChaosAPI.Events;
using ChaosAPI.Events.Vanilla.Gameplay;
using ChaosAPI.Utilities;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;

namespace ChaosAPI.Patches.Events;

/// <summary>
/// Patch to invoke <see cref="AfterMurderEvent"/> after a kill animation is performed.
/// </summary>
[HarmonyPatch]
public static class KillAnimationMurderEventPatch
{
    public static MethodBase TargetMethod()
    {
        return Helpers.GetStateMachineMoveNext<KillAnimation>(nameof(KillAnimation.CoPerformKill))!;
    }

    public static void Postfix(Il2CppObjectBase __instance)
    {
        var wrapper = new StateMachineWrapper<KillAnimation>(__instance);
        if (wrapper.GetState() != 1)
        {
            return;
        }

        var source = wrapper.GetParameter<PlayerControl>("source");
        var target = wrapper.GetParameter<PlayerControl>("target");

        var afterMurderEvent = new AfterMurderEvent(source, target, Helpers.GetBodyById(target.PlayerId));
        afterMurderEvent.InvokeEvent();
    }
}
