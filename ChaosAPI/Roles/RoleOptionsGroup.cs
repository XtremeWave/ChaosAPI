using UnityEngine;

namespace ChaosAPI.Roles;

/// <summary>
/// Represents a group of roles.
/// </summary>
/// <param name="Name">The group's name.</param>
/// <param name="Color">The group's <see cref="Color"/>.</param>
/// <param name="Priority">The priority to sort by on role setting screen. Negative means first.</param>
public record struct RoleOptionsGroup(string Name, Color Color, int Priority = 0)
{
    /// <summary>
    /// Gets the default group for crewmates.
    /// </summary>
    public static RoleOptionsGroup Crewmate { get; } = new("ChaosApi.RoleTeam.Crewmate.Group", Palette.CrewmateBlue, -2);

    /// <summary>
    /// Gets the default group for impostors.
    /// </summary>
    public static RoleOptionsGroup Impostor { get; } = new("ChaosApi.RoleTeam.Impostor.Group", Palette.ImpostorRed, -1);

    /// <summary>
    /// Gets the default group for neutral roles.
    /// </summary>
    public static RoleOptionsGroup Neutral { get; } = new("ChaosApi.RoleTeam.Neutral.Group", Color.gray);
}
