using ChaosAPI.Modifiers.Types;
using ChaosAPI.Translation;

namespace ChaosAPI.Example.Modifiers;

public class HighPriorityModifier : GameModifier
{
    public override string ModifierName => ChaosLocaleManager.Get("modifier.highPriority");

    public override string GetDescription()
    {
        return ChaosLocaleManager.Get("modifier.highPriority.TabDescription");
    }

    public override int GetAssignmentChance()
    {
        return 100;
    }

    public override int GetAmountPerGame()
    {
        return 1;
    }

    public override int Priority()
    {
        return 100;
    }
}
