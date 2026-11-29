using ChaosAPI.Example.Options.Modifiers;
using ChaosAPI.GameOptions;
using ChaosAPI.Modifiers;
using ChaosAPI.Modifiers.Types;
using ChaosAPI.Translation;
using ChaosAPI.Utilities.Assets;
using UnityEngine;

namespace ChaosAPI.Example.Modifiers;

public class CaptainModifier : GameModifier
{
    public override string ModifierName => ChaosLocaleManager.Get("modifier.captain");
    public override LoadableAsset<Sprite>? ModifierIcon => ExampleAssets.CallMeetingButton;

    public override void OnDeath(DeathReason reason)
    {
        Player.RemoveModifier(this);
    }

    public override string GetDescription()
    {
        return ChaosLocaleManager.Get("modifier.captain.TabDescription");
    }

    public override int GetAssignmentChance()
    {
        return (int)OptionGroupSingleton<CaptainModifierSettings>.Instance.Chance;
    }

    public override int GetAmountPerGame()
    {
        return (int)OptionGroupSingleton<CaptainModifierSettings>.Instance.Amount;
    }
}
