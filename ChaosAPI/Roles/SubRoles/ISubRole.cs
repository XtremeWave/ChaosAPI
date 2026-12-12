using System.Collections.Generic;
using ChaosAPI.GameOptions;
using ChaosAPI.Hud;
using ChaosAPI.Modifiers;
using ChaosAPI.Translation;

namespace ChaosAPI.Roles.SubRoles;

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
    string Name => ChaosLocaleManager.Get(NameLocale);

    /// <summary>
    /// Gets the locale key of the secondary role's name.
    /// </summary>
    string NameLocale => ChaosLocaleManager.BuildTranslationId(IdPrefix, IdPart);

    /// <summary>
    /// Gets the localized description of the secondary role.
    /// </summary>
    string Description => ChaosLocaleManager.Get(DescriptionLocale);

    /// <summary>
    /// Gets the locale key of the secondary role's description.
    /// </summary>
    string DescriptionLocale => ChaosLocaleManager.BuildTranslationId(IdPrefix, IdPart, "Description");

    /// <summary>
    /// Gets which main roles this secondary role may be assigned to.
    /// </summary>
    RoleFaction Faction { get; }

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
