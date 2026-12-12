using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using ChaosAPI.Colors;
using ChaosAPI.Events;
using ChaosAPI.GameEnd;
using ChaosAPI.GameModes;
using ChaosAPI.GameOptions;
using ChaosAPI.Hud;
using ChaosAPI.Keybinds;
using ChaosAPI.LocalSettings;
using ChaosAPI.MeetingAbilities;
using ChaosAPI.Modifiers;
using ChaosAPI.Presets;
using ChaosAPI.Roles;
using ChaosAPI.Roles.SubRoles;
using ChaosAPI.Utilities;

namespace ChaosAPI.PluginLoading;

/// <summary>
/// Chaos Plugin manager.
/// </summary>
[SuppressMessage("Major Code Smell", "S3011:Reflection should not be used to increase accessibility of classes, methods, or fields", Justification = "Intended behaviour.")]
public sealed class ChaosPluginManager
{
    internal delegate bool TypeRegistrationHandler(Type type, in RegistrationContext context);

    internal readonly record struct RegistrationContext(ChaosPluginInfo PluginInfo, IChaosPlugin ChaosPlugin, BasePlugin BasePlugin, List<Type> Roles);

    private ChaosPluginManager()
    {
    }

    internal const BindingFlags DeclaredInstanceMembers = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
    internal const BindingFlags DeclaredStaticMembers = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    private readonly Dictionary<string, ChaosPluginInfo> _registeredPlugins = [];

    internal ChaosPluginInfo[] RegisteredPlugins { get; private set; } = [];
    internal ChaosPluginInfo[] RegisteredPluginsWithOptions { get; private set; } = [];
    internal ChaosPluginInfo[] PluginsWithOptionsOrGameModes { get; private set; } = [];

    internal Dictionary<ChaosPluginInfo, List<Type>> QueuedRoleRegistrations { get; } = [];
    internal static ChaosPluginManager Instance { get; } = new();
    internal static ConfigFile ChaosApiConfig { get; private set; } = null!;
    internal static ChaosPluginInfo ChaosApiPluginInfo { get; private set; } = null!;

    private static readonly (string LogContext, TypeRegistrationHandler Handler)[] RegistrationHandlers =
    [
        ("events in", ChaosEventManager.RegisterEvents),
        ("event type", ChaosEventManager.RegisterEventType),
        ("options for", ModdedOptionsManager.RegisterGroup),
        ("local settings for", LocalSettingsManager.RegisterLocalTabs),
        ("color class", PaletteManager.RegisterColors),
        ("role for", CustomRoleManager.RegisterRole),
        ("modifier", ModifierManager.RegisterModifier),
        ("button", CustomButtonManager.RegisterButton),
        ("keybind class", KeybindManager.RegisterKeybinds),
        ("gamemode", CustomGameModeManager.RegisterGameMode),
        ("game over", GameOverManager.RegisterGameOver),
        ("meeting ability", MeetingButtonManager.RegisterMeetingButton),
        ("targeted meeting ability", MeetingButtonManager.RegisterTargetedMeetingButton),
    ];

    private static readonly (string LogContext, Action Handler)[] RegistrationFinalisers =
    [
        ("color", PaletteManager.RegisterAllColors),
        ("button", CustomButtonManager.RegisterAllButtons),
        ("modifier", ModifierManager.RegisterAllModifiers),
        ("event", ChaosEventManager.OnLoadFinalize),
        ("plugin", Instance.FinaliseLoading),
    ];

    /// <summary>
    /// Get a chaos plugin by its GUID.
    /// </summary>
    /// <param name="pluginId">The plugin GUID.</param>
    /// <returns>A <see cref="ChaosPluginInfo"/>.</returns>
    public static ChaosPluginInfo? GetPluginByGuid(string pluginId)
    {
        return Instance._registeredPlugins.GetValueOrDefault(pluginId);
    }

    internal void Initialize(BasePlugin chaosApiPlugin, IChaosPlugin apiPlugin)
    {
        CustomGameModeManager.RegisterDefaultMode();
        CustomGameModeManager.GetAndSetGameMode();

        if (IL2CPPChainloader.Instance.Plugins.TryGetValue(ChaosApiPlugin.Id, out var newPlugin))
        {
            var registrationTimer = Stopwatch.StartNew();
            var info = RegisterPlugin(typeof(ChaosPluginManager).Assembly, apiPlugin, newPlugin, chaosApiPlugin);

            ChaosApiConfig = info.PluginConfig;
            ChaosApiPluginInfo = info;

            registrationTimer.Stop();
            Info($"Registered Chaos API as mod in {registrationTimer.ElapsedMilliseconds}ms.");
        }

        IL2CPPChainloader.Instance.PluginLoad += (pluginInfo, assembly, plugin) =>
        {
            if (plugin is not IChaosPlugin chaosPlugin || pluginInfo.Metadata.GUID == ChaosApiPlugin.Id)
            {
                return;
            }

            var registrationTimer = Stopwatch.StartNew();
            RegisterPlugin(assembly, chaosPlugin, pluginInfo, plugin);
            registrationTimer.Stop();
            Info($"Registered mod {pluginInfo.Metadata.Name} with Chaos API in {registrationTimer.ElapsedMilliseconds}ms.");
        };

        IL2CPPChainloader.Instance.Finished += () =>
        {
            foreach (var (logContext, handler) in RegistrationFinalisers)
            {
                try
                {
                    handler();
                }
                catch (Exception e)
                {
                    Error($"Failed to finalise {logContext} registry: {e}");
                }
            }
        };
    }

    private void FinaliseLoading()
    {
        // Cache all the registered plugins into an array for easy access
        RegisteredPlugins = [.. _registeredPlugins.Values];
        RegisteredPluginsWithOptions = [.. RegisteredPlugins.Where(m => m.ChaosPlugin.DisplayOnOptionsMenu)];
        PluginsWithOptionsOrGameModes = [.. RegisteredPlugins.Where(m => m.ChaosPlugin.DisplayOnOptionsMenu || m.GameModes.Count > 0)];
    }

    private ChaosPluginInfo RegisterPlugin(Assembly assembly, IChaosPlugin plugin, PluginInfo pluginInfo, BasePlugin basePlugin)
    {
        var info = new ChaosPluginInfo(plugin, pluginInfo, assembly);
        var roles = new List<Type>();

        var oldConfigSetting = info.PluginConfig.SaveOnConfigSet;
        info.PluginConfig.SaveOnConfigSet = false;

        ProcessAssemblyTypes(assembly, info, basePlugin, plugin, roles);

        info.PluginConfig.Save();
        info.PluginConfig.SaveOnConfigSet = oldConfigSetting;

        info.InternalOptionGroups.Sort(ModdedOptionsManager.Comparer);

        QueuedRoleRegistrations.Add(info, roles);
        _registeredPlugins.Add(pluginInfo.Metadata.GUID, info);

        info.SavePublicCollections();

        PresetManager.CreateDefaultPreset(info);
        PresetManager.LoadPresets(info);

        return info;
    }

    private static void ProcessAssemblyTypes(Assembly assembly, ChaosPluginInfo info, BasePlugin basePlugin, IChaosPlugin plugin, List<Type> roles)
    {
        if (plugin.ForceRegisterEvents)
        {
            Warning("For optimisation reasons, ChaosAPI no longer automatically searches every type for events. Please use RegisterEventContainerAttribute moving forward.");
        }

        var context = new RegistrationContext(info, plugin, basePlugin, roles);

        foreach (var type in assembly.GetTypes())
        {
            if (type.IsDefined<ChaosIgnoreAttribute>())
                continue;

            // Secondary roles are collected outside the handler chain on purpose: the chain stops at the
            // first handler that returns true, so an ISubRole type that also matches an earlier handler
            // would be silently skipped. Registration is idempotent.
            SecondaryRoleManager.RegisterSubRole(type, in context);

            foreach (var (logContext, handler) in RegistrationHandlers)
            {
                try
                {
                    if (handler(type, in context))
                        break;
                }
                catch (Exception e)
                {
                    Error($"Failed to register {logContext} in {type.Name}: {e}");
                }
            }
        }
    }
}
