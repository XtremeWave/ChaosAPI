using ChaosAPI.Example.GameOver;
using ChaosAPI.Example.Roles;
using ChaosAPI.GameEnd;
using ChaosAPI.Hud;
using ChaosAPI.Keybinds;
using ChaosAPI.Utilities.Assets;
using UnityEngine;

namespace ChaosAPI.Example.Buttons;

public class NeutralKillerButton : CustomActionButton
{
    public override string Name => "button.winGame";
    public override float Cooldown => 0f;
    public override LoadableAsset<Sprite> Sprite => ExampleAssets.ExampleButton;
    public override ChaosKeybind Keybind => ExampleKeybinds.NeutralWinKeybind;

    protected override void OnClick()
    {
        CustomGameOver.Trigger<NeutralKillerGameOver>([PlayerControl.LocalPlayer.Data]);
    }

    public override bool Enabled(RoleBehaviour? role)
    {
        return role is NeutralKillerRole;
    }
}
