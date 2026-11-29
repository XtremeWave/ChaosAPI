using System.Linq;
using ChaosAPI.LocalSettings;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Reactor.Localization;
using Reactor.Localization.Providers;
using Reactor.Utilities;

namespace ChaosAPI.Translation;

/// <summary>
/// Provides customized localization support, integrating ChaosAPI translations into Reactor's localization system.
/// </summary>
public class ChaosLocalizationProvider : LocalizationProvider
{
    /// <inheritdoc />
    public override int Priority => ReactorPriority.Normal;
    private static LocalizationProvider? _reactorProvider;
    private static bool _loadedStrings;

    /// <inheritdoc />
    public override bool TryGetText(StringNames stringName, out string? result)
    {
        if (ChaosLocaleManager.StringNamesLookup.TryGetValue(stringName, out var key))
        {
            result = ChaosLocaleManager.Get(key);
            return true;
        }

        result = null;
        return false;
    }

    /// <inheritdoc />
    public override bool TryGetTextFormatted(StringNames stringName, Il2CppReferenceArray<Il2CppSystem.Object> parts, out string? result)
    {
        if (!TryGetText(stringName, out result)) return false;

        result = Il2CppSystem.String.Format(result, parts);
        return true;
    }

    /// <inheritdoc />
    public override void OnLanguageChanged(SupportedLangs newLanguage)
    {
        _reactorProvider ??= LocalizationManager.Providers.First(x => x is HardCodedLocalizationProvider);

        if (ChaosLocaleManager.LangCultureList.TryGetValue((ChaosLanguage)newLanguage, out var culture))
        {
            ChaosApiPlugin.Culture = new(culture);
        }

        if (!_loadedStrings)
        {
            ChaosLocaleManager.LoadExternalLocale();
            _loadedStrings = true;
        }

        foreach (var tab in LocalSettingsTab.TabGroups)
        {
            if (tab.Key == null)
            {
                break;
            }

            tab.Key.text = $"<b>{LocalSettingsTab.GetShortName(tab.Value.Translate())}</b>";
        }

        /*Warning($"<?xml version='1.0' encoding='UTF-8'?>");
        Warning($"<resources>");
        foreach (var stringName in TranslationController.Instance.currentLanguage.AllStrings)
        {
            var value = stringName.Value.Replace("\n", "\\%nl\\%");
            value = value.Replace("{", "[");
            value = value.Replace("}", "]");
            Warning($"<string name=\"{stringName.Key}\">{value}</string>");
        }
        Warning($"</resources>");*/
    }
}
