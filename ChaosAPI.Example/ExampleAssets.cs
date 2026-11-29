using System.Reflection;
using ChaosAPI.Utilities.Assets;

namespace ChaosAPI.Example;

public static class ExampleAssets
{
    private static readonly Assembly _assembly = typeof(ExampleAssets).Assembly;

    public static LoadableResourceAsset ExampleButton { get; } = new("ChaosAPI.Example.Resources.ExampleButton.png", _assembly);
    public static LoadableResourceAsset CallMeetingButton { get; } = new("ChaosAPI.Example.Resources.CallMeeting.png", _assembly);

    // Credit to EpicHorrors for the teleport button asset.
    public static LoadableResourceAsset TeleportButton { get; } = new("ChaosAPI.Example.Resources.TeleportButton.png", _assembly);
    public static LoadableResourceAsset SharpshootButton { get; } = new("ChaosAPI.Example.Resources.SharpshootButton.png", _assembly);
    public static LoadableResourceAsset Banner { get; } = new("ChaosAPI.Example.Resources.FortniteBanner.jpeg", _assembly);
}
