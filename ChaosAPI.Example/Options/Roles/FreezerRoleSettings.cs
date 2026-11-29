using ChaosAPI.Example.Roles;
using ChaosAPI.GameOptions;
using ChaosAPI.GameOptions.Attributes;
using ChaosAPI.Utilities;
using ChaosAPI.Utilities.Assets;

namespace ChaosAPI.Example.Options.Roles;

public class FreezerRoleSettings : AbstractOptionGroup<FreezerRole>
{
    public override OptionNotifConfiguration Configuration => new(
        Palette.Blue,
        TmpSpriteUtils.CreateSpriteAsset(
            ChaosAssets.ImpostorFile.LoadAsset(),
            "ApiExample.Role.Impostor.FreezerRole"));
    public override string GroupName => "ApiExample.Role.Freezer";

    [ModdedNumberOption("ApiExample.Role.Freezer.Settings.FreezeDuration", 1, 15, 1, ChaosNumberSuffixes.Seconds)]
    public float FreezeDuration { get; set; } = 5;

    [ModdedNumberOption("ApiExample.Role.Freezer.Settings.FreezeUses", 1, 5)]
    public float FreezeUses { get; set; } = 1;
}
