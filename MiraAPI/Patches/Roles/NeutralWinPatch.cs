using HarmonyLib;
using MiraAPI.Roles.Neutral;

namespace MiraAPI.Patches.Roles;

/// <summary>
/// Lets neutral roles decide their own win instead of the vanilla team-based result.
/// </summary>
/// <remarks>
/// <see cref="RoleBehaviour.DidWin"/> is called once per player when the game ends, so overriding it is
/// the only way to put a neutral player into the winner list. A role that does not implement
/// <see cref="INeutralWinCondition"/>, or returns <see langword="null"/>, keeps the vanilla behaviour.
/// </remarks>
[HarmonyPatch(typeof(RoleBehaviour), nameof(RoleBehaviour.DidWin))]
internal static class NeutralWinPatch
{
    public static bool Prefix(RoleBehaviour __instance, GameOverReason gameOverReason, ref bool __result)
    {
        if (__instance is not INeutralWinCondition neutral)
        {
            return true;
        }

        if (neutral.TryDecideWin(gameOverReason) is not { } won)
        {
            return true;
        }

        __result = won;
        return false;
    }
}
