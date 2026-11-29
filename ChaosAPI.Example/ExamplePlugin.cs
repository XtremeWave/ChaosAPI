using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using ChaosAPI.PluginLoading;
using ChaosAPI.Translation;
using HarmonyLib;
using Reactor;
using Reactor.Networking;
using Reactor.Networking.Attributes;

namespace ChaosAPI.Example;

[BepInAutoPlugin("chaos.example", "ChaosExampleMod")]
[BepInProcess("Among Us.exe")]
[BepInDependency(ReactorPlugin.Id)]
[BepInDependency(ChaosApiPlugin.Id)]
[ReactorModFlags(ModFlags.RequireOnAllClients)]
public partial class ExamplePlugin : BasePlugin, IChaosPlugin
{
    public ExamplePlugin()
    {
        ChaosLocaleManager.Register("chaos.example", typeof(ExamplePlugin).Assembly);
    }

    public Harmony Harmony { get; } = new(Id);
    public string OptionsTitleText { get; } = "Chaos API\nExample Mod";
    public string CustomOptionMenuNameTwo { get; } = "Example Options";

    /// <inheritdoc />
    public bool ForceRegisterEvents => false;

    public ConfigFile GetConfigFile()
    {
        return Config;
    }

    public override void Load()
    {
        ExampleEventHandlers.Initialize();
        Harmony.PatchAll();
    }
}
