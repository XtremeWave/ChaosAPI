/*
using HarmonyLib;
using ChaosAPI.GameModes;

namespace ChaosAPI.Patches.GameModes;

[HarmonyPatch(typeof(NormalGameManager))]
internal static class NormalGameManagerPatches
{
    [HarmonyPrefix, HarmonyPatch(nameof(NormalGameManager.IsNormal))]
    public static void IsNormal(ref bool __result)
    {
        if (CustomGameModeManager.ActiveMode != null)
        {
            __result = !CustomGameModeManager.ActiveMode.IsHideAndSeek;
        }
    }
}
*/
