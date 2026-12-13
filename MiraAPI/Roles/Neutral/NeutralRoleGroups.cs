using UnityEngine;

namespace MiraAPI.Roles.Neutral;

/// <summary>
/// The five neutral sub-factions used for grouping on the role settings screen and in the wiki.
/// </summary>
/// <remarks>
/// Neutral is not one alignment. A mod that ships several neutral roles has to spread them across
/// categories, otherwise every neutral role lands in a single undifferentiated list. These presets are
/// <see cref="RoleOptionsGroup"/> values, so a neutral role reuses the same grouping type as every other
/// role instead of inventing a parallel enum.
/// </remarks>
public static class NeutralRoleGroups
{
    /// <summary>
    /// Gets the group for neutral roles that win alongside the crew without killing.
    /// </summary>
    public static RoleOptionsGroup Benign { get; } =
        new("MiraApi.RoleTeam.Neutral.Benign", new Color(0.62f, 0.78f, 0.85f), 0);

    /// <summary>
    /// Gets the group for neutral roles whose win condition harms a specific player.
    /// </summary>
    public static RoleOptionsGroup Evil { get; } =
        new("MiraApi.RoleTeam.Neutral.Evil", new Color(0.55f, 0.35f, 0.72f), 1);

    /// <summary>
    /// Gets the group for neutral roles that kill to win.
    /// </summary>
    public static RoleOptionsGroup Killing { get; } =
        new("MiraApi.RoleTeam.Neutral.Killing", new Color(0.65f, 0.16f, 0.18f), 2);

    /// <summary>
    /// Gets the group for neutral roles that do not fit a team objective at all.
    /// </summary>
    public static RoleOptionsGroup Outlier { get; } =
        new("MiraApi.RoleTeam.Neutral.Outlier", new Color(0.85f, 0.65f, 0.25f), 3);

    /// <summary>
    /// Gets the group for neutral roles that only act after death.
    /// </summary>
    public static RoleOptionsGroup Afterlife { get; } =
        new("MiraApi.RoleTeam.Neutral.Afterlife", new Color(0.42f, 0.58f, 0.78f), 4);
}
