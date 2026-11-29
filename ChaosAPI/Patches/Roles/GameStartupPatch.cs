using ChaosAPI.GameModes;
using ChaosAPI.PluginLoading;
using ChaosAPI.Roles;
using ChaosAPI.Utilities.Assets;
using HarmonyLib;

namespace ChaosAPI.Patches.Roles;

[HarmonyPatch(typeof(MainMenuManager))]
public static class GameStartupPatch
{
    private static bool _runOnce;

    /// <summary>
    /// This is used for registering roles when the game opens, might be a janky solution, but it works.
    /// </summary>
    [HarmonyPostfix]
    [HarmonyPatch(nameof(MainMenuManager.Start))]
    public static void StartPostfix()
    {
        if (_runOnce)
        {
            return;
        }

        _runOnce = true;
        foreach (var mode in CustomGameModeManager.IdToModeMap.Values)
        {
            if (mode.Icon != null)
            {
                mode.TmpIcon = TmpSpriteUtils.CreateSpriteAsset(mode.Icon.LoadAsset(), $"ChaosApi.Gamemode.{mode.Name.Replace(" ", string.Empty)}.png", 1.35f);
            }
        }

        if (ChaosPluginManager.Instance.QueuedRoleRegistrations.Count <= 0)
        {
            return;
        }

        foreach (var queue in ChaosPluginManager.Instance.QueuedRoleRegistrations)
        {
            CustomRoleManager.RegisterRoleTypes(queue.Value, queue.Key);
        }

        ChaosPluginManager.Instance.QueuedRoleRegistrations.Clear();
        CustomRoleManager.RegisterInRoleManager();
    }
}
