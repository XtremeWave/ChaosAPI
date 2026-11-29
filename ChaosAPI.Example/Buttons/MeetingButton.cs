using ChaosAPI.Example.Modifiers;
using ChaosAPI.Hud;
using ChaosAPI.Keybinds;
using ChaosAPI.Modifiers;
using ChaosAPI.Utilities.Assets;
using UnityEngine;

namespace ChaosAPI.Example.Buttons;

public class MeetingButton : CustomActionButton
{
    public override string Name => "button.callMeeting";
    public override float Cooldown => 15;
    public override int MaxUses => 3;

    public override LoadableAsset<Sprite> Sprite => ExampleAssets.ExampleButton;
    public override ChaosKeybind? Keybind => ChaosGlobalKeybinds.ModifierPrimaryAbility;

    public override bool Enabled(RoleBehaviour? role)
    {
        return PlayerControl.LocalPlayer != null && PlayerControl.LocalPlayer.HasModifier<CaptainModifier>();
    }

    protected override void OnClick()
    {
        var bt = ShipStatus.Instance.EmergencyButton;

        PlayerControl.LocalPlayer.NetTransform.Halt();
        var minigame = Object.Instantiate(bt.MinigamePrefab, Camera.main!.transform, false);

        var taskAdderGame = minigame.TryCast<TaskAdderGame>();
        if (taskAdderGame)
        {
            taskAdderGame!.SafePositionWorld = bt.SafePositionLocal + (Vector2)bt.transform.position;
        }

        minigame.transform.localPosition = new Vector3(0f, 0f, -50f);
        minigame.Begin(null);

        if (UsesLeft == 0 && PlayerControl.LocalPlayer.HasModifier<CaptainModifier>())
        {
            PlayerControl.LocalPlayer.RpcRemoveModifier<CaptainModifier>();
        }
    }
}
