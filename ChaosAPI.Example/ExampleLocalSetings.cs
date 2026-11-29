using BepInEx.Configuration;
using ChaosAPI.LocalSettings;
using ChaosAPI.LocalSettings.Attributes;
using ChaosAPI.Utilities;
using UnityEngine;

namespace ChaosAPI.Example;

public class ExampleLocalSettings(ConfigFile config) : LocalSettingsTab(config)
{
    public override string TabName => "settings.chaosExample";
    protected override bool ShouldCreateLabels => false;

    public override LocalSettingTabAppearance TabAppearance => new()
    {
        ToggleActiveColor = Color.blue,
        ToggleInactiveColor = Color.red,
    };

    [LocalSettingsButton]
    public LocalSettingsButton ExampleButton { get; private set; } = new("settings.chaosExample.button.exampleButton", OnExampleButtonClick);

    [LocalToggleSetting]
    public ConfigEntry<bool> ExampleToggle { get; private set; } = config.Bind("General", "Example Bool", true);

    [LocalToggleSetting]
    public ConfigEntry<bool> ExampleToggle2 { get; private set; } = config.Bind("General", "Example Bool 2", false);

    [LocalSliderSetting(suffixType: ChaosNumberSuffixes.Percent, formatString: "0", roundValue: true)]
    public ConfigEntry<float> ExampleSlider { get; private set; } = config.Bind("General", "Slider", 50f);

    [LocalNumberSetting]
    public ConfigEntry<float> ExampleNumber { get; private set; } = config.Bind("General", "Example Number", 4f);

    [LocalNumberSetting(min: 0.1f, max: 2.5f, increment: 0.1f, formatString: "0.0", suffixType: ChaosNumberSuffixes.Multiplier)]
    public ConfigEntry<float> ExampleFloatNumber { get; private set; } = config.Bind("General", "Example Multiplier", 1f);

    [LocalEnumSetting]
    public ConfigEntry<ExampleEnumSetting> ExampleEnum { get; private set; } = config.Bind("General", "Example Enum", ExampleEnumSetting.Fries);

    private static void OnExampleButtonClick()
    {
        LocalSettingsTabSingleton<ChaosApiSettings>.Instance.Open();
    }
}

public enum ExampleEnumSetting
{
    Cheeseburger,
    Sandwich,
    Fries,
    ChickenNuggets,
}
