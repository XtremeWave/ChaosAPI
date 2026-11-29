using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using ChaosAPI.Events;
using ChaosAPI.GameModes;
using ChaosAPI.GameOptions;
using ChaosAPI.Hud;
using ChaosAPI.MeetingAbilities;
using ChaosAPI.Modifiers;
using ChaosAPI.Presets;

// ReSharper disable UnusedAutoPropertyAccessor.Global
namespace ChaosAPI.PluginLoading;

/// <summary>
/// Represents an <see cref="IChaosPlugin"/>.
/// </summary>
public class ChaosPluginInfo
{
    internal ChaosPluginInfo(IChaosPlugin chaosPlugin, PluginInfo info, Assembly assembly)
    {
        ChaosPlugin = chaosPlugin;
        PluginConfig = chaosPlugin.GetConfigFile();
        PluginInfo = info;
        PluginId = info.Metadata.GUID;
        PluginAssembly = assembly;
    }

    /// <summary>
    /// Gets the plugin's ID, as defined in the plugin's BepInEx metadata.
    /// </summary>
    public string PluginId { get; }

    /// <summary>
    /// Gets the plugin's instance as an <see cref="IChaosPlugin"/>.
    /// </summary>
    public IChaosPlugin ChaosPlugin { get; }

    /// <summary>
    /// Gets the plugin's BepInEx metadata.
    /// </summary>
    public PluginInfo PluginInfo { get; }

    /// <summary>
    /// Gets the plugin's <see cref="ConfigFile"/>.
    /// </summary>
    public ConfigFile PluginConfig { get; }

    /// <summary>
    /// Gets the plugin's <see cref="Assembly"/>.
    /// </summary>
    public Assembly PluginAssembly { get; }

    /// <summary>
    /// Gets a value indicating whether the plugin is in debug mode.
    /// </summary>
    public bool DebugMode => ChaosPlugin.DebugMode;

    /// <summary>
    /// Gets a <see cref="IReadOnlyCollection{T}"/> of this <see cref="IChaosPlugin"/>'s <see cref="BaseModifier"/>s. This is not safe for <see cref="BaseModifier"/>s with constructors.
    /// </summary>
    public IReadOnlyCollection<BaseModifier> Modifiers { get; private set; } = null!;

    /// <summary>
    /// Gets a <see cref="IReadOnlyCollection{T}"/> of this <see cref="IChaosPlugin"/>'s <see cref="AbstractOptionGroup"/>s.
    /// </summary>
    public IReadOnlyCollection<AbstractOptionGroup> OptionGroups { get; private set; } = null!;

    /// <summary>
    /// Gets a <see cref="IReadOnlyCollection{T}"/> of this <see cref="IChaosPlugin"/>'s <see cref="IModdedOption"/>s.
    /// </summary>
    public IReadOnlyCollection<IModdedOption> Options { get; private set; } = null!;

    /// <summary>
    /// Gets a <see cref="ReadOnlyDictionary{TKey, TValue}"/> of Role IDs and the <see cref="RoleBehaviour"/> object they are associated with.
    /// </summary>
    public ReadOnlyDictionary<ushort, RoleBehaviour> Roles { get; private set; } = null!;

    /// <summary>
    /// Gets a <see cref="IReadOnlyCollection{T}"/> of this <see cref="IChaosPlugin"/>'s <see cref="CustomActionButton"/>.
    /// </summary>
    public IReadOnlyCollection<CustomActionButton> Buttons { get; private set; } = null!;

    /// <summary>
    /// Gets a <see cref="IReadOnlyCollection{T}"/> of this <see cref="IChaosPlugin"/>'s <see cref="TargetedMeetingButton"/>.
    /// </summary>
    public IReadOnlyCollection<TargetedMeetingButton> TargetedMeetingButtons { get; private set; } = null!;

    /// <summary>
    /// Gets a <see cref="IReadOnlyCollection{T}"/> of this <see cref="IChaosPlugin"/>'s <see cref="MeetingActionButton"/>.
    /// </summary>
    public IReadOnlyCollection<MeetingActionButton> MeetingButtons { get; private set; } = null!;

    /// <summary>
    /// Gets a <see cref="IReadOnlyCollection{T}"/> of this <see cref="IChaosPlugin"/>'s <see cref="OptionPreset"/>s.
    /// </summary>
    public IReadOnlyCollection<OptionPreset> Presets { get; internal set; } = null!;

    /// <summary>
    /// Gets a <see cref="IReadOnlyCollection{T}"/> of this <see cref="IChaosPlugin"/>'s <see cref="ChaosEvent"/> types.
    /// </summary>
    public IReadOnlyCollection<Type> EventTypes { get; internal set; } = null!;

    /// <summary>
    /// Gets a read only dictionary of Game Mode IDs and the AbstractGameMode object they are associated with.
    /// </summary>
    /// <returns>Read only dictionary of IDs and Game Modes.</returns>
    public ReadOnlyDictionary<uint, AbstractGameMode> GetModes()
    {
        return new ReadOnlyDictionary<uint, AbstractGameMode>(GameModes);
    }

    internal void SavePublicCollections()
    {
        Presets = [.. InternalPresets];
        Modifiers = [.. InternalModifiers];
        OptionGroups = [.. InternalOptionGroups];
        Options = [.. InternalOptions];
        Roles = new(InternalRoles);
        Buttons = [.. InternalButtons];
        MeetingButtons = [.. InternalMeetingButtons];
        TargetedMeetingButtons = [.. InternalTargetedMeetingButtons];
        EventTypes = [.. InternalEventTypes];
    }

    internal List<OptionPreset> InternalPresets { get; } = [];
    internal List<IModdedOption> InternalOptions { get; } = [];
    internal List<BaseModifier> InternalModifiers { get; } = [];
    internal List<CustomActionButton> InternalButtons { get; } = [];
    internal List<AbstractOptionGroup> InternalOptionGroups { get; } = [];
    internal List<MeetingActionButton> InternalMeetingButtons { get; } = [];
    internal List<TargetedMeetingButton> InternalTargetedMeetingButtons { get; } = [];
    internal List<Type> InternalEventTypes { get; } = [];

    internal Dictionary<uint, AbstractGameMode> GameModes { get; } = [];
    internal Dictionary<ushort, RoleBehaviour> InternalRoles { get; } = [];
}
