using System.Collections.Generic;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using MiraAPI.Translation;

namespace MiraAPI.Roles.SubRoles;

/// <summary>
/// Interface for secondary roles. A secondary role is assigned on top of a player's main role,
/// independently of the vanilla <c>RoleBehaviour</c>, and every player can hold at most one.
/// </summary>
/// <remarks>
/// Implementations must have a public parameterless constructor so they can be created from a
/// network payload on every client.
/// </remarks>
public interface ISubRole : IOptionable
{
    /// <summary>
    /// Gets the prefix used to build this secondary role's translation keys.
    /// </summary>
    string IdPrefix => GetType().Namespace!;

    /// <summary>
    /// Gets the part used to build this secondary role's translation keys.
    /// </summary>
    string IdPart => GetType().Name;

    /// <summary>
    /// Gets the localized name of the secondary role.
    /// </summary>
    string Name => MiraLocaleManager.Get(NameLocale);

    /// <summary>
    /// Gets the locale key of the secondary role's name.
    /// </summary>
    string NameLocale => MiraLocaleManager.BuildTranslationId(IdPrefix, IdPart);

    /// <summary>
    /// Gets the localized description of the secondary role.
    /// </summary>
    string Description => MiraLocaleManager.Get(DescriptionLocale);

    /// <summary>
    /// Gets the locale key of the secondary role's description.
    /// </summary>
    string DescriptionLocale => MiraLocaleManager.BuildTranslationId(IdPrefix, IdPart, "Description");

    /// <summary>
    /// Gets which main roles this secondary role may be assigned to.
    /// </summary>
    RoleFaction Faction { get; }

    /// <summary>
    /// Gets the role group this secondary role belongs to, or <see langword="null"/> to use its faction's
    /// default group.
    /// </summary>
    /// <remarks>
    /// Reuses <see cref="RoleOptionsGroup"/> rather than a bespoke enum. Real mods split neutral into
    /// several sub-factions (killing, benign, evil, outlier), which a four-value faction enum cannot
    /// express; main roles already expose their grouping through this same type, so the settings page can
    /// group secondary roles the same way it groups roles.
    /// </remarks>
    RoleOptionsGroup? Group => null;

    /// <summary>
    /// Gets the main-role group this secondary role is restricted to, or <see langword="null"/> to allow
    /// any main role matching <see cref="Faction"/>.
    /// </summary>
    /// <remarks>
    /// Compared by <see cref="RoleOptionsGroup.Name"/>, not by colour or priority: a mod can restyle a
    /// group without changing which secondary roles it accepts.
    /// </remarks>
    RoleOptionsGroup? RequiredMainGroup => null;

    /// <summary>
    /// Gets how many players may receive this secondary role in a single game.
    /// </summary>
    /// <returns>The maximum amount for one game.</returns>
    /// <remarks>
    /// Defaults to the <c>Amount</c> option of this role's
    /// <see cref="ISubRoleAssignmentSettings"/> group, which automatically gives option sync and preset
    /// support. Override only when the count is not backed by an option.
    /// </remarks>
    int GetAmountPerGame()
    {
        return SecondaryRoleManager.GetSettings(GetType()) is { } settings
            ? (int)System.Math.Round(settings.Amount.Value)
            : 0;
    }

    /// <summary>
    /// Gets the chance, in percent, for each of those slots to actually be granted.
    /// </summary>
    /// <returns>A value between 0 and 100.</returns>
    /// <remarks>
    /// Defaults to the <c>Chance</c> option of this role's <see cref="ISubRoleAssignmentSettings"/> group.
    /// </remarks>
    int GetAssignmentChance()
    {
        return SecondaryRoleManager.GetSettings(GetType()) is { } settings
            ? (int)System.Math.Round(settings.Chance.Value)
            : 0;
    }

    /// <summary>
    /// Gets the assignment ordering priority. Higher values are handled first, which lets
    /// faction-specific secondary roles claim players before universal ones.
    /// </summary>
    int Priority => 0;

    /// <summary>
    /// Determines whether an add-on may be given to a player holding this secondary role.
    /// </summary>
    /// <param name="modifier">The add-on being tested.</param>
    /// <returns><see langword="true"/> if the add-on may be assigned.</returns>
    bool IsModifierApplicable(BaseModifier modifier) => true;

    /// <summary>
    /// Called on every client when this secondary role is granted to a player.
    /// </summary>
    /// <param name="player">The player receiving the secondary role.</param>
    void OnAssign(PlayerControl player)
    {
    }

    /// <summary>
    /// Called on every client when this secondary role is taken away from a player.
    /// </summary>
    /// <param name="player">The player losing the secondary role.</param>
    void OnRemove(PlayerControl player)
    {
    }

    /// <summary>
    /// Called once per frame on the owning client while this secondary role is active.
    /// </summary>
    /// <param name="player">The player holding the secondary role.</param>
    void Update(PlayerControl player)
    {
    }

    /// <summary>
    /// Gets the action buttons this secondary role adds to its holder.
    /// </summary>
    /// <returns>The buttons to register, or an empty sequence.</returns>
    IEnumerable<CustomActionButton> RegisterButtons() => [];
}
