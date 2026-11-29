using ChaosAPI.GameModes;
using HarmonyLib;

namespace ChaosAPI.Patches.GameModes;

[HarmonyPatch(typeof(ProgressTracker), nameof(ProgressTracker.Start))]
internal static class ProgressTrackerPatch
{
    public static bool Prefix(ProgressTracker __instance)
    {
        if (CustomGameModeManager.ActiveMode == null || CustomGameModeManager.ActiveMode.ShowTaskBar) return true;
        __instance.gameObject.SetActive(false);
        return false;
    }
}
