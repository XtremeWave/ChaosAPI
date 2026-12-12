using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using ChaosAPI.LocalSettings.Attributes;
using ChaosAPI.PluginLoading;
using ChaosAPI.Utilities;

namespace ChaosAPI.LocalSettings;

/// <summary>
/// Manages <see cref="LocalSettingsTab"/>s.
/// </summary>
public static class LocalSettingsManager
{
    internal static readonly Dictionary<Type, LocalSettingsTab> TypeToTab = [];
    internal static readonly List<LocalSettingsTab> Tabs = [];
    internal static readonly List<LocalSettingsTab> AvailableTabs = [];

    internal static bool RegisterLocalTabs(Type type, in ChaosPluginManager.RegistrationContext context)
    {
        if (!type.IsAssignableTo(typeof(LocalSettingsTab)))
        {
            return false;
        }

        if (TypeToTab.ContainsKey(type))
        {
            Error($"Local settings tab {type.Name} already exists.");
            return false;
        }

        // This registrar passes constructor arguments, so an abstract type fails with MissingMethod or
        // MemberAccess, and the outer catch reports it under the generic "options for" context.
        if (type.IsAbstract || type.ContainsGenericParameters)
        {
            Warning($"Skipping local settings tab {type.Name}: abstract types and open generics cannot be instantiated.");
            return true;
        }

        if (Activator.CreateInstance(type, context.BasePlugin.Config) is not LocalSettingsTab tabInstance)
        {
            return false;
        }

        Tabs.Add(tabInstance);

        if (tabInstance.ShouldCreateButton)
        {
            AvailableTabs.Add(tabInstance);
        }

        TypeToTab.Add(type, tabInstance);

        Helpers.SetInstance(typeof(LocalSettingsTabSingleton<>), type, tabInstance);

        foreach (var property in type.GetProperties(ChaosPluginManager.DeclaredInstanceMembers))
        {
            if (property.IsDefined<LocalSettingsButtonAttribute>())
            {
                if (property.GetValue(tabInstance) is not LocalSettingsButton button)
                {
                    Error($"Option property {property.Name} in {type.Name} has to be a settings button.");
                    continue;
                }

                button.Tab = tabInstance;
                tabInstance.Buttons.Add(button);
                continue;
            }

            if (!property.TryGetCustomAttribute<LocalSettingAttribute>(out var attribute))
            {
                continue;
            }

            if (!typeof(ConfigEntryBase).IsAssignableFrom(property.PropertyType))
            {
                continue;
            }

            if (property.GetValue(tabInstance) is not ConfigEntryBase configEntry)
            {
                Error($"Option property {property.Name} in {type.Name} has to be a config entry.");
                continue;
            }

            attribute.CreateSetting(type, configEntry);
        }

        if (!context.ChaosPlugin.DebugMode)
            return true;

        foreach (var field in type.GetFields(ChaosPluginManager.DeclaredInstanceMembers)
            .Where(f => !f.IsAutoPropertyBackingField()
                && (f.FieldType.IsAssignableTo(typeof(ConfigEntryBase)) || f.FieldType.IsAssignableTo(typeof(LocalSettingsButton)))))
        {
            Error($"{field.Name} is a field, not a property. Use properties for local settings or buttons.");
        }

        return true;
    }
}
