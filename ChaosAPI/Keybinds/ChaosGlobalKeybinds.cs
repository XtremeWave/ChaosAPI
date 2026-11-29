using Rewired;

namespace ChaosAPI.Keybinds;

/// <summary>
/// Class containing all default <see cref="ChaosKeybind"/>s.
/// Recommended for cross-mod compatibility.
/// Controller bindings are unassigned by default.
/// </summary>
[RegisterCustomKeybinds]
public static class ChaosGlobalKeybinds
{
    /// <summary>
    /// Gets the keybind for primary abilities.
    /// </summary>
    public static ChaosKeybind PrimaryAbility { get; } = new("Primary Ability", KeyboardKeyCode.T);

    /// <summary>
    /// Gets the keybind for secondary abilities.
    /// </summary>
    public static ChaosKeybind SecondaryAbility { get; } = new("Secondary Ability", KeyboardKeyCode.Y);

    /// <summary>
    /// Gets the keybind for Tertiary abilities.
    /// </summary>
    public static ChaosKeybind TertiaryAbility { get; } = new("Tertiary Ability", KeyboardKeyCode.U);

    /// <summary>
    /// Gets the keybind for primary modifier abilities.
    /// </summary>
    public static ChaosKeybind ModifierPrimaryAbility { get; } = new("Modifier Primary Ability", KeyboardKeyCode.I);

    /// <summary>
    /// Gets the keybind for secondary modifier abilities.
    /// </summary>
    public static ChaosKeybind ModifierSecondaryAbility { get; } = new("Modifier Secondary Ability", KeyboardKeyCode.O);

    /// <summary>
    /// Gets the keybind for Tertiary modifier abilities.
    /// </summary>
    public static ChaosKeybind ModifierTertiaryAbility { get; } = new("Modifier Tertiary Ability", KeyboardKeyCode.P);
}
