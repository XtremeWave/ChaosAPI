using ChaosAPI.GameOptions.OptionTypes;

namespace ChaosAPI.Roles.SubRoles;

/// <summary>
/// Implemented by the option group that carries a secondary role's assignment settings.
/// </summary>
/// <remarks>
/// The group supplies the two options; <see cref="ISubRole.GetAmountPerGame"/> and
/// <see cref="ISubRole.GetAssignmentChance"/> read them by default, so the option values are the single
/// source of truth and are covered by the normal option sync and preset save/load.
/// Properties must be declared on the concrete group: option scanning uses
/// <see cref="System.Reflection.BindingFlags.DeclaredOnly"/>.
/// </remarks>
public interface ISubRoleAssignmentSettings
{
    /// <summary>
    /// Gets the option controlling how many players may receive the secondary role.
    /// </summary>
    ModdedNumberOption Amount { get; }

    /// <summary>
    /// Gets the option controlling the chance, in percent, of each slot being granted.
    /// </summary>
    ModdedNumberOption Chance { get; }
}
