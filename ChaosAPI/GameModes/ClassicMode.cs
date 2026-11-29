using ChaosAPI.PluginLoading;
using ChaosAPI.Utilities.Assets;
using UnityEngine;

namespace ChaosAPI.GameModes;

/// <summary>
/// The classic game mode.
/// </summary>
[ChaosIgnore]
public class ClassicMode : AbstractGameMode
{
    /// <inheritdoc/>
    public override string Name => "ChaosApi.Gamemode.Classic";

    /// <inheritdoc/>
    public override string Description => "ChaosApi.Gamemode.Classic.Description";

    /// <inheritdoc/>
    public override LoadableAsset<Sprite> Icon => ChaosAssets.ClassicGamemodeIcon;
}
