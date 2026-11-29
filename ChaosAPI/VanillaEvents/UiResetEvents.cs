using ChaosAPI.Events;
using ChaosAPI.Events.Chaos;
using ChaosAPI.Hud;
using ChaosAPI.LocalSettings;

namespace ChaosAPI.VanillaEvents;

[RegisterEventContainer]
internal static class UiResetEvents
{
    [RegisterEvent]
    public static void ResetButtonParents(UiButtonResetEvent _)
    {
        var wikiButton = ChaosHudHelper.VanillaMatchInfoButton;
        var subButton = ChaosHudHelper.SubmergedFloorButton;
        var modDisplay = ChaosHudHelper.ModifierDisplayOnRight ? ChaosHudHelper.ModifierDisplayObject : null!;
        if (wikiButton)
        {
            wikiButton.transform.SetParent(null);
        }

        if (subButton)
        {
            subButton.transform.SetParent(null);
        }

        if (modDisplay)
        {
            modDisplay.transform.SetParent(null);
        }
    }

    [RegisterEvent(-900)]
    public static void PlaceWikiButton(UiButtonPostResetEvent @event)
    {
        var wikiButton = ChaosHudHelper.VanillaMatchInfoButton;
        if (!wikiButton)
        {
            return;
        }

        var firstRow = @event.MainTopUiRow;
        var secondRow = @event.SecondTopUiRow;
        var opts = LocalSettingsTabSingleton<ChaosApiSettings>.Instance;
        wikiButton.transform.SetParent(opts.WikiOnBottomRow.Value ? secondRow.transform : firstRow.transform);
    }

    [RegisterEvent(-800)]
    public static void PlaceSubmergedButton(UiButtonPostResetEvent @event)
    {
        var subButton = ChaosHudHelper.SubmergedFloorButton;
        if (!subButton)
        {
            return;
        }

        var secondRow = @event.SecondTopUiRow;
        subButton.transform.SetParent(secondRow.transform);
    }

    [RegisterEvent(-700)]
    public static void PlaceModifierUi(UiButtonPostResetEvent @event)
    {
        var modDisplay = ChaosHudHelper.ModifierDisplayOnRight ? ChaosHudHelper.ModifierDisplayObject : null!;
        if (!modDisplay)
        {
            return;
        }

        var secondRow = @event.SecondTopUiRow;
        modDisplay.transform.SetParent(secondRow.transform);
    }
}
