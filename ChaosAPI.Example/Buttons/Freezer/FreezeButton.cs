using ChaosAPI.Example.Modifiers.Freezer;
using ChaosAPI.Example.Options.Roles;
using ChaosAPI.Example.Roles;
using ChaosAPI.GameOptions;
using ChaosAPI.Hud;
using ChaosAPI.Keybinds;
using ChaosAPI.Modifiers;
using ChaosAPI.Utilities;
using ChaosAPI.Utilities.Assets;
using UnityEngine;

namespace ChaosAPI.Example.Buttons.Freezer;

public class FreezeButton : CustomActionButton<PlayerControl>
{
    public override string Name => "button.freeze";

    public override float Cooldown => OptionGroupSingleton<FreezerRoleSettings>.Instance.FreezeDuration;
    public override bool PauseTimerInVent => true;

    public override LoadableAsset<Sprite> Sprite => ExampleAssets.ExampleButton;
    public override ChaosKeybind? Keybind => ChaosGlobalKeybinds.PrimaryAbility;

    protected override void OnClick()
    {
        Target?.RpcAddModifier<FreezeModifier>();
    }

    public override PlayerControl? GetTarget()
    {
        return PlayerControl.LocalPlayer.GetClosestPlayer(true, Distance);
    }

    public override void SetOutline(bool active)
    {
        Target?.cosmetics.SetOutline(active, new Il2CppSystem.Nullable<Color>(Palette.Blue));
    }

    public override bool IsTargetValid(PlayerControl? target)
    {
        return true;
    }

    public override bool Enabled(RoleBehaviour? role)
    {
        return role is FreezerRole;
    }
}
