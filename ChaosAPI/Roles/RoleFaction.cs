namespace ChaosAPI.Roles;

/// <summary>
/// Determines which main roles a secondary role or an add-on may be assigned to.
/// This is separate from <see cref="ModdedRoleTeams"/>, which classifies main roles.
/// </summary>
/// <remarks>
/// Main roles are classified by <see cref="ModdedRoleTeams"/> (crewmate, impostor and
/// <see cref="ModdedRoleTeams.Custom"/> for neutral). Secondary roles and add-ons use the four values
/// below instead, because they never carry their own team: they only restrict who may receive them.
/// Combining factions ("crewmate or neutral", "anything but impostor") is deliberately not supported by
/// this enum; express that through <c>ISubRole.IsModifierApplicable</c> or the add-on hooks.
/// </remarks>
public enum RoleFaction
{
    /// <summary>
    /// Only players whose main role belongs to the crewmate team.
    /// </summary>
    Crewmate,

    /// <summary>
    /// Only players whose main role belongs to the impostor team.
    /// </summary>
    Impostor,

    /// <summary>
    /// Only players whose main role is neutral (a custom role using <see cref="ModdedRoleTeams.Custom"/>).
    /// </summary>
    NeutralOnly,

    /// <summary>
    /// Any player, regardless of their main role.
    /// </summary>
    Universal,
}
