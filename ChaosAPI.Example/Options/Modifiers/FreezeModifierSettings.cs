using ChaosAPI.Example.Modifiers.Freezer;
using ChaosAPI.GameOptions;
using ChaosAPI.GameOptions.Attributes;

namespace ChaosAPI.Example.Options.Modifiers;

public class FreezeModifierSettings : AbstractOptionGroup<FreezeModifier>
{
    public override string GroupName => "options.freezeModifierSettings";

    [ModdedToggleOption("options.freezeModifierSettings.useColor")]
    public bool UseColor { get; set; } = true;
}
