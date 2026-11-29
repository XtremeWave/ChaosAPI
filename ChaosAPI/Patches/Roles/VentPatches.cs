using ChaosAPI.Roles;
using ChaosAPI.Utilities;
using HarmonyLib;
using UnityEngine;

namespace ChaosAPI.Patches.Roles;

/// <summary>
/// <see cref="Vent"/> patches for <see cref="ICustomRole"/>s.
/// </summary>
[HarmonyPatch(typeof(Vent))]
public static class VentPatches
{
    /// <summary>
    /// Set outline to player's <see cref="ICustomRole.RoleColor"/>.
    /// </summary>
    [HarmonyPostfix]
    [HarmonyPatch(nameof(Vent.SetOutline))]
    public static void SetOutlinePostfix(Vent __instance, bool on, bool mainTarget)
    {
        if (PlayerControl.LocalPlayer.Data.Role is not ICustomRole customRole)
        {
            return;
        }

        var color = customRole.RoleColor;

        __instance.myRend.material.SetFloat(ShaderID.Outline, on ? 1 : 0);
        __instance.myRend.material.SetColor(ShaderID.OutlineColor, color);
        __instance.myRend.material.SetColor(ShaderID.AddColor, mainTarget ? color : Color.clear);
    }
}
