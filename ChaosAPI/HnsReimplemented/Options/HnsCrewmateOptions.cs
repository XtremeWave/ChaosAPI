using ChaosAPI.GameModes;
using ChaosAPI.GameOptions;
using ChaosAPI.GameOptions.OptionTypes;
using ChaosAPI.Utilities;

namespace ChaosAPI.HnsReimplemented.Options;

/// <summary>
/// Crewmate options for Hide and Seek.
/// </summary>
// ReSharper disable once ClassNeverInstantiated.Global (Justification: Instantiated via Activator.CreateInstance.)
public class HnsCrewmateOptions : AbstractOptionGroup<HideAndSeekMode>
{
    /// <inheritdoc />
    public override string GroupName => "Crewmates";

    /// <summary>
    /// Gets the player speed.
    /// </summary>
    public ModdedNumberOption PlayerSpeed { get; } = new(
        "Player Speed",
        1f,
        0.5f,
        3f,
        0.25f,
        "#",
        "#",
        ChaosNumberSuffixes.Multiplier,
        "0.00");

    /// <summary>
    /// Gets the hiding time.
    /// </summary>
    public ModdedNumberOption HidingTime { get; } = new(
        "Hiding Time",
        200,
        160,
        300,
        20,
        "#",
        "#",
        ChaosNumberSuffixes.Seconds);

    /// <summary>
    /// Gets the limits of a crewmate's vision.
    /// </summary>
    public ModdedNumberOption CrewmateVision { get; } = new(
        "Crewmate Vision",
        0.6f,
        0.25f,
        1,
        0.05f,
        "#",
        "#",
        ChaosNumberSuffixes.Multiplier,
        "0.00");

    /// <summary>
    /// Gets a flag that toggles flashlight vision.
    /// </summary>
    public ModdedToggleOption FlashlightMode { get; } = new(
        "Flashlight Mode",
        true);

    /// <summary>
    /// Gets the range of a crewmate's flashlight.
    /// </summary>
    public ModdedNumberOption CrewmateFlashlightSize { get; } = new(
        "Crewmate Flashlight Size",
        0.35f,
        0.1f,
        0.5f,
        0.05f,
        "#",
        "#",
        ChaosNumberSuffixes.Multiplier)
    {
        Visible = () => OptionGroupSingleton<HnsCrewmateOptions>.Instance.FlashlightMode.Value,
    };

    /// <summary>
    /// Gets the maximum number of times a crewmate can vent.
    /// </summary>
    public ModdedNumberOption MaxVentUses { get; } = new(
        "Max Vent Uses",
        1,
        0,
        5,
        1,
        "#",
        "#",
        ChaosNumberSuffixes.None);

    /// <summary>
    /// Gets the maximum amount of time a crewmate can spend inside a vent.
    /// </summary>
    public ModdedNumberOption MaxTimeInVent { get; } = new(
        "Max Time in Vent",
        3,
        1,
        10,
        1,
        "#",
        "#",
        ChaosNumberSuffixes.Seconds)
    {
        Visible = () => (int)OptionGroupSingleton<HnsCrewmateOptions>.Instance.MaxVentUses.Value > 0,
    };

    /// <summary>
    /// Gets the visibility of player names.
    /// </summary>
    public ModdedToggleOption ShowNames { get; } = new(
        "Show Names",
        false);
}
