using UnityEngine;

namespace ChaosAPI.Roles.SubRoles;

/// <summary>
/// Provides the option-menu ordering and colour used by each <see cref="RoleFaction"/> bucket.
/// </summary>
/// <remarks>
/// Lower values are displayed first, matching <c>AbstractOptionGroup.GroupPriority</c>.
/// Add-ons can reuse the same constants so both layers line up in the options menu.
/// </remarks>
public static class FactionGroupPriority
{
    /// <summary>
    /// Priority of the crewmate bucket.
    /// </summary>
    public const uint Crewmate = 0;

    /// <summary>
    /// Priority of the impostor bucket.
    /// </summary>
    public const uint Impostor = 1000;

    /// <summary>
    /// Priority of the neutral-only bucket.
    /// </summary>
    public const uint NeutralOnly = 2000;

    /// <summary>
    /// Priority of the universal bucket.
    /// </summary>
    public const uint Universal = 3000;

    /// <summary>
    /// Gets the option-menu priority for a faction bucket.
    /// </summary>
    /// <param name="faction">The faction to look up.</param>
    /// <returns>The group priority.</returns>
    public static uint For(RoleFaction faction)
    {
        return faction switch
        {
            RoleFaction.Crewmate => Crewmate,
            RoleFaction.Impostor => Impostor,
            RoleFaction.NeutralOnly => NeutralOnly,
            _ => Universal,
        };
    }

    /// <summary>
    /// Gets the header colour for a faction bucket.
    /// </summary>
    /// <param name="faction">The faction to look up.</param>
    /// <returns>The colour used by the options menu header.</returns>
    public static Color ColorOf(RoleFaction faction)
    {
        return faction switch
        {
            RoleFaction.Crewmate => Palette.CrewmateBlue,
            RoleFaction.Impostor => Palette.ImpostorRed,
            RoleFaction.NeutralOnly => Color.gray,
            _ => ChaosApiPlugin.DefaultHeaderColor,
        };
    }
}
