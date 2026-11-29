using BepInEx.Unity.IL2CPP.Utils.Collections;
using ChaosAPI.GameModes;
using HarmonyLib;

namespace ChaosAPI.Patches.GameModes;

[HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.CoBegin))]
internal static class IntroCutscenePatch
{
    public static bool Prefix(IntroCutscene __instance, ref CppIEnumerator __result)
    {
        if (CustomGameModeManager.ActiveMode?.ShowGameModeIntroCutscene != true) return true;
        __result = CustomGameModeManager.ActiveMode.IntroCutscene(__instance).WrapToIl2Cpp();
        return false;
    }
}
