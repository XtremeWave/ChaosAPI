using System.Reflection;
using Reactor.Utilities;
using UnityEngine;

namespace ChaosAPI.Utilities.Assets;

/// <summary>
/// A static class that contains various assets used in the Chaos API.
/// </summary>
public static class ChaosAssets
{
    private static readonly Assembly Assembly = typeof(ChaosAssets).Assembly;

    static ChaosAssets()
    {
        var boxTex = SpriteTools.LoadTextureFromResourcePath(
            "ChaosAPI.Resources.RoundedBox.png",
            Assembly);
        var boxSprite = Sprite.Create(
            boxTex,
            new Rect(0, 0, boxTex.width, boxTex.height),
            new Vector2(0.5f, 0.5f),
            100f,
            0U,
            SpriteMeshType.FullRect,
            new Vector4(20, 20, 20, 20));

        RoundedBox = new LoadableAssetWrapper<Sprite>(boxSprite);
    }

    /// <summary>
    /// Gets the <see cref="Color32"/> used for teal highlighting in UI.
    /// </summary>
    public static Color32 AcceptedTeal { get; } = new(43, 233, 198, 255);

    /// <summary>
    /// Gets the Chaos API <see cref="AssetBundle"/>.
    /// </summary>
    public static AssetBundle ChaosAssetBundle { get; } = AssetBundleManager.Load(Assembly, "chaosbundle");

    /// <summary>
    /// Gets the ModifierDisplay prefab.
    /// </summary>
    public static LoadableAsset<GameObject> ModifierDisplay { get; } = new LoadableBundleAsset<GameObject>("Modifiers", ChaosAssetBundle);

    /// <summary>
    /// Gets the Popup prefab for saving presets.
    /// </summary>
    public static LoadableAsset<GameObject> PresetSavePopup { get; } = new LoadableBundleAsset<GameObject>("PresetSavePopup", ChaosAssetBundle);

    /// <summary>
    /// Gets the Refresh Icon <see cref="Sprite"/>.
    /// </summary>
    public static LoadableAsset<Sprite> RefreshIcon { get; } = new LoadableBundleAsset<Sprite>("refresh", ChaosAssetBundle);

    /// <summary>
    /// Gets the Folder Icon <see cref="Sprite"/>.
    /// </summary>
    public static LoadableAsset<Sprite> FolderIcon { get; } = new LoadableBundleAsset<Sprite>("freePlay_folderTaskRoom", ChaosAssetBundle);

    /// <summary>
    /// Gets the empty <see cref="Sprite"/> asset.
    /// </summary>
    public static LoadableResourceAsset Empty { get; } = new("ChaosAPI.Resources.Empty.png", Assembly);

    /// <summary>
    /// Gets the RoundedBox <see cref="Sprite"/>, which is a rounded rectangle used for UI elements.
    /// </summary>
    public static LoadableAsset<Sprite> RoundedBox { get; }

    /// <summary>
    /// Gets the Next Button sprite.
    /// </summary>
    public static LoadableResourceAsset NextButton { get; } = new("ChaosAPI.Resources.NextButton.png", Assembly);

    /// <summary>
    /// Gets the Chaos settings icon.
    /// </summary>
    public static LoadableResourceAsset SettingsIcon { get; } = new("ChaosAPI.Resources.Settings.png", Assembly);

    /// <summary>
    /// Gets the highlighted Next Button sprite.
    /// </summary>
    public static LoadableResourceAsset NextButtonActive { get; } = new("ChaosAPI.Resources.NextButtonActive.png", Assembly);

    /// <summary>
    /// Gets the Cog icon used in Role Settings Menu.
    /// </summary>
    public static LoadableResourceAsset Cog { get; } = new("ChaosAPI.Resources.Cog.png", Assembly);

    /// <summary>
    /// Gets the Checkmark Box used in the Settings Menu.
    /// </summary>
    public static LoadableResourceAsset CheckmarkBox { get; } = new("ChaosAPI.Resources.CheckMarkBox.png", Assembly);

    /// <summary>
    /// Gets the Reset Box used in the Settings Menu.
    /// </summary>
    public static LoadableResourceAsset ResetButton { get; } = new("ChaosAPI.Resources.ResetButton.png", Assembly);

    /// <summary>
    /// Gets the Checkmark used in the Settings Menu.
    /// </summary>
    public static LoadableResourceAsset Checkmark { get; } = new("ChaosAPI.Resources.Checkmark.png", Assembly);

    /// <summary>
    /// Gets the white CategoryHeader used in the Settings Menu.
    /// </summary>
    public static LoadableResourceAsset CategoryHeader { get; } = new("ChaosAPI.Resources.CategoryHeader.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the Keybind icons.
    /// </summary>
    public static LoadableResourceAsset KeybindButton { get; } = new("ChaosAPI.Resources.KeybindButton.png", Assembly);

    /// <summary>
    /// Gets the sprite used for crewmate role files in TaskAdderGame.
    /// </summary>
    public static LoadableResourceAsset CrewmateFile { get; } = new("ChaosAPI.Resources.CrewmateFile.png", Assembly);

    /// <summary>
    /// Gets the sprite used for impostor role files in TaskAdderGame.
    /// </summary>
    public static LoadableResourceAsset ImpostorFile { get; } = new("ChaosAPI.Resources.ImpostorFile.png", Assembly);

    /// <summary>
    /// Gets the sprite used for custom team role files in TaskAdderGame.
    /// </summary>
    public static LoadableResourceAsset CustomTeamFile { get; } = new("ChaosAPI.Resources.CustomFile.png", Assembly);

    /// <summary>
    /// Gets the sprite used for modifier file in TaskAdderGame.
    /// </summary>
    public static LoadableResourceAsset ModifierFile { get; } = new("ChaosAPI.Resources.ModifierFile.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the Classic gamemode.
    /// </summary>
    public static LoadableResourceAsset ClassicGamemodeIcon { get; } = new("ChaosAPI.Resources.ClassicGamemodeIcon.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the Hide n Seek gamemode.
    /// </summary>
    public static LoadableResourceAsset HnSGamemodeIcon { get; } = new("ChaosAPI.Resources.HnSGamemodeIcon.png", Assembly);

    /// <summary>
    /// Gets the sprite used for timed modifier file in TaskAdderGame.
    /// </summary>
    public static LoadableResourceAsset TimedModifierFile { get; } = new("ChaosAPI.Resources.TimedModifierFile.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the new chat button while hovering.
    /// </summary>
    public static LoadableResourceAsset ChatHoverSprite { get; } = new("ChaosAPI.Resources.NormalChatHover.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the new chat button while hovering.
    /// </summary>
    public static LoadableResourceAsset ChatIdleSprite { get; } = new("ChaosAPI.Resources.NormalChatIdle.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the new chat button while hovering.
    /// </summary>
    public static LoadableResourceAsset ChatOpenSprite { get; } = new("ChaosAPI.Resources.NormalChatOpen.png", Assembly);

    /// <summary>
    /// Gets the sprite used for players button while hovering.
    /// </summary>
    public static LoadableResourceAsset WikiPlayersButtonHoverSprite { get; } = new("ChaosAPI.Resources.Wiki.SidebarPlayersButtonHover.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the players button while hovering.
    /// </summary>
    public static LoadableResourceAsset WikiPlayersButtonIdleSprite { get; } = new("ChaosAPI.Resources.Wiki.SidebarPlayersButtonIdle.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the players button while hovering.
    /// </summary>
    public static LoadableResourceAsset WikiPlayersButtonOpenSprite { get; } = new("ChaosAPI.Resources.Wiki.SidebarPlayersButtonOpen.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the settings button while hovering.
    /// </summary>
    public static LoadableResourceAsset WikiSettingsButtonHoverSprite { get; } = new("ChaosAPI.Resources.Wiki.SidebarSettingsButtonHover.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the settings button while hovering.
    /// </summary>
    public static LoadableResourceAsset WikiSettingsButtonIdleSprite { get; } = new("ChaosAPI.Resources.Wiki.SidebarSettingsButtonIdle.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the settings button while hovering.
    /// </summary>
    public static LoadableResourceAsset WikiSettingsButtonOpenSprite { get; } = new("ChaosAPI.Resources.Wiki.SidebarSettingsButtonOpen.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset WikiRolesButtonHoverSprite { get; } = new("ChaosAPI.Resources.Wiki.SidebarRolesButtonHover.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset WikiRolesButtonIdleSprite { get; } = new("ChaosAPI.Resources.Wiki.SidebarRolesButtonIdle.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset WikiRolesButtonOpenSprite { get; } = new("ChaosAPI.Resources.Wiki.SidebarRolesButtonOpen.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the modifiers button while hovering.
    /// </summary>
    public static LoadableResourceAsset WikiModifiersButtonHoverSprite { get; } = new("ChaosAPI.Resources.Wiki.SidebarModifiersButtonHover.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the modifiers button while hovering.
    /// </summary>
    public static LoadableResourceAsset WikiModifiersButtonIdleSprite { get; } = new("ChaosAPI.Resources.Wiki.SidebarModifiersButtonIdle.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the modifiers button while hovering.
    /// </summary>
    public static LoadableResourceAsset WikiModifiersButtonOpenSprite { get; } = new("ChaosAPI.Resources.Wiki.SidebarModifiersButtonOpen.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset GroupCountHoverSprite { get; } = new("ChaosAPI.Resources.Wiki.GroupCountHover.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset GroupCountIdleSprite { get; } = new("ChaosAPI.Resources.Wiki.GroupCountIdle.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset GroupFactionHoverSprite { get; } = new("ChaosAPI.Resources.Wiki.GroupFactionHover.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset GroupFactionIdleSprite { get; } = new("ChaosAPI.Resources.Wiki.GroupFactionIdle.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset GroupNoneHoverSprite { get; } = new("ChaosAPI.Resources.Wiki.GroupNoneHover.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset GroupNoneIdleSprite { get; } = new("ChaosAPI.Resources.Wiki.GroupNoneIdle.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset SearchClearHoverSprite { get; } = new("ChaosAPI.Resources.Wiki.SearchClearHover.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset SearchClearIdleSprite { get; } = new("ChaosAPI.Resources.Wiki.SearchClearIdle.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset SearchIconHoverSprite { get; } = new("ChaosAPI.Resources.Wiki.SearchIconHover.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset SearchIconIdleSprite { get; } = new("ChaosAPI.Resources.Wiki.SearchIconIdle.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset SortingAzHoverSprite { get; } = new("ChaosAPI.Resources.Wiki.SortingAzHover.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset SortingAzIdleSprite { get; } = new("ChaosAPI.Resources.Wiki.SortingAzIdle.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset SortingZaHoverSprite { get; } = new("ChaosAPI.Resources.Wiki.SortingZaHover.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset SortingZaIdleSprite { get; } = new("ChaosAPI.Resources.Wiki.SortingZaIdle.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset VisibleAllHoverSprite { get; } = new("ChaosAPI.Resources.Wiki.VisibleAllHover.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset VisibleAllIdleSprite { get; } = new("ChaosAPI.Resources.Wiki.VisibleAllIdle.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset VisibleOffHoverSprite { get; } = new("ChaosAPI.Resources.Wiki.VisibleOffHover.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset VisibleOffIdleSprite { get; } = new("ChaosAPI.Resources.Wiki.VisibleOffIdle.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset VisibleOnHoverSprite { get; } = new("ChaosAPI.Resources.Wiki.VisibleOnHover.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the roles button while hovering.
    /// </summary>
    public static LoadableResourceAsset VisibleOnIdleSprite { get; } = new("ChaosAPI.Resources.Wiki.VisibleOnIdle.png", Assembly);

    /// <summary>
    /// Gets the sprite used for crewmates.
    /// </summary>
    public static LoadableResourceAsset IconCrewmate { get; } = new("ChaosAPI.Resources.Wiki.IconCrewmate.png", Assembly);

    /// <summary>
    /// Gets the sprite used for impostors.
    /// </summary>
    public static LoadableResourceAsset IconImpostor { get; } = new("ChaosAPI.Resources.Wiki.IconImpostor.png", Assembly);

    /// <summary>
    /// Gets the sprite used for neutrals.
    /// </summary>
    public static LoadableResourceAsset IconNeutral { get; } = new("ChaosAPI.Resources.Wiki.IconNeutral.png", Assembly);

    /// <summary>
    /// Gets the sprite used for the player list.
    /// </summary>
    public static LoadableResourceAsset IconPlayerList { get; } = new("ChaosAPI.Resources.Wiki.IconPlayerList.png", Assembly);

    /// <summary>
    /// Gets the sprite used for settings.
    /// </summary>
    public static LoadableResourceAsset IconSettings { get; } = new("ChaosAPI.Resources.Wiki.IconSettings.png", Assembly);

    /// <summary>
    /// Gets the sprite used for terminology.
    /// </summary>
    public static LoadableResourceAsset IconTerminology { get; } = new("ChaosAPI.Resources.Wiki.IconTerminology.png", Assembly);

    /// <summary>
    /// Gets the Page switching sprite.
    /// </summary>
    public static LoadableResourceAsset PageLeftHover { get; } = new("ChaosAPI.Resources.Wiki.PageLeftHover.png", Assembly);

    /// <summary>
    /// Gets the Page switching sprite.
    /// </summary>
    public static LoadableResourceAsset PageLeftIdle { get; } = new("ChaosAPI.Resources.Wiki.PageLeftIdle.png", Assembly);

    /// <summary>
    /// Gets the Page switching sprite.
    /// </summary>
    public static LoadableResourceAsset PageRightHover { get; } = new("ChaosAPI.Resources.Wiki.PageRightHover.png", Assembly);

    /// <summary>
    /// Gets the Page switching sprite.
    /// </summary>
    public static LoadableResourceAsset PageRightIdle { get; } = new("ChaosAPI.Resources.Wiki.PageRightIdle.png", Assembly);

    /// <summary>
    /// Gets the sprite used below the tab icons in the wiki.
    /// </summary>
    public static LoadableResourceAsset TabButtonContainer { get; } = new("ChaosAPI.Resources.Wiki.TabButtonContainer.png", Assembly);

    internal static LoadableResourceAsset BlankSprite { get; } = new("ChaosAPI.Resources.BlankSprite.png", Assembly);
}
