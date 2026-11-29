using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using AmongUs.Data;
using ChaosAPI.Utilities;
using Reactor.Localization.Utilities;
using UnityEngine;

namespace ChaosAPI.Translation;

/// <summary>
/// The locale manager to handle translations and more.
/// </summary>
public static class ChaosLocaleManager
{
    private const string LangDirectory = "chaos_languages";
    private const string RefPrefix = "@ref:";
    private const int MaxDepth = 10;

    // Language, XML Name, then Value

    /// <summary>
    /// Gets the dictionary containing all loaded localization strings, organized by language and XML name.
    /// </summary>
    public static Dictionary<ChaosLanguage, Dictionary<string, string>> Locale { get; } = [];

    /// <summary>
    /// Gets the list of mod GUIDs that have been registered with the localization manager.
    /// </summary>
    public static readonly List<string> RegisteredModIds = [];

    /// <summary>
    /// Gets a dictionary mapping registered string keys to their corresponding <see cref="StringNames"/> enum values.
    /// </summary>
    public static readonly Dictionary<string, StringNames> RegisteredStringNames = [];
    internal static readonly Dictionary<StringNames, string> StringNamesLookup = [];

    /// <summary>
    /// Gets a dictionary mapping <see cref="ChaosLanguage"/> values to their standard language codes.
    /// </summary>
    public static Dictionary<ChaosLanguage, string> LangList { get; } = new()
    {
        // Vanilla
        { ChaosLanguage.English, "en_US" },
        { ChaosLanguage.Latam, "es_419" },
        { ChaosLanguage.Brazilian, "pt_BR" },
        { ChaosLanguage.Portuguese, "pt_PT" },
        { ChaosLanguage.Korean, "ko_KR" },
        { ChaosLanguage.Russian, "ru_RU" },
        { ChaosLanguage.Dutch, "nl_NL" },
        { ChaosLanguage.Filipino, "fil_PH" },
        { ChaosLanguage.French, "fr_FR" },
        { ChaosLanguage.German, "de_DE" },
        { ChaosLanguage.Italian, "it_IT" },
        { ChaosLanguage.Japanese, "ja_JP" },
        { ChaosLanguage.Spanish, "es_ES" },
        { ChaosLanguage.SChinese, "zh_CN" },
        { ChaosLanguage.TChinese, "zh_TW" },
        { ChaosLanguage.Irish, "ga_IE" },

        // Custom
        { ChaosLanguage.Polish, "pl_PL" },
        { ChaosLanguage.Turkish, "tr_TR" },
        { ChaosLanguage.Swedish, "sv_SE" },
        { ChaosLanguage.Lithuanian, "lt_LT" },
        { ChaosLanguage.Czech, "cs_CZ" },
        { ChaosLanguage.LChinese, "lzh_CN" },
        { ChaosLanguage.Greek, "el_GR" },
        { ChaosLanguage.Arabic, "arb" },
        { ChaosLanguage.Hebrew, "heb" },
    };
    private static readonly Dictionary<string, ChaosLanguage> ReverseLangLookup =
        LangList.ToDictionary(x => x.Value, x => x.Key);

    /// <summary>
    /// Gets a dictionary mapping <see cref="ChaosLanguage"/> values to their standard language codes.
    /// </summary>
    public static Dictionary<ChaosLanguage, string> LangCultureList { get; } =
        LangList.ToDictionary(x => x.Key, x => x.Value.Replace('_', '-'));

    /// <summary>
    /// Gets the current language from Among Us settings.
    /// </summary>
    public static ChaosLanguage CurrentLanguage
    {
        get
        {
            try
            {
                var langName = DataManager.Settings.Language.CurrentLanguage;
                return (ChaosLanguage)langName;
            }
            catch
            {
                return ChaosLanguage.English;
            }
        }
    }

    /// <inheritdoc cref="Register(string, string, Assembly)"/>
    [Obsolete("Pass typeof(YourPlugin).Assembly directly to Register for better performance. This will be removed in a future version.")]
    public static void Register(string modGuid)
    {
        LoadInternalStrings(Assembly.GetCallingAssembly(), modGuid);
    }

    /// <inheritdoc cref="Register(string, string, Assembly)"/>
    public static void Register(string modGuid, Assembly assembly)
    {
        LoadInternalStrings(assembly, modGuid);
    }

    /// <inheritdoc cref="Register(string, string, Assembly)"/>
    [Obsolete("Pass typeof(YourPlugin).Assembly directly to Register for better performance. This will be removed in a future version.")]
    public static void Register(string modGuid, string internalName)
    {
        LoadInternalStrings(Assembly.GetCallingAssembly(), internalName, modGuid);
    }

    /// <summary>
    /// Registers translations for a mod.
    /// Call once per mod during plugin Load().
    /// </summary>
    /// <param name="modGuid">The mod GUID (e.g., "chaos.example").</param>
    /// <param name="internalName">The mod's root namespace (e.g., "chaos.api").</param>
    /// <param name="assembly">The <see cref="Assembly"/> to load the strings from.</param>
    public static void Register(string modGuid, string internalName, Assembly assembly)
    {
        LoadInternalStrings(assembly, internalName, modGuid);
    }

    /// <inheritdoc cref="Get(ChaosLanguage, string, string)"/>
    public static string Get(string key, string fallback = "")
    {
        return Get(CurrentLanguage, key, string.IsNullOrEmpty(fallback) ? key : fallback);
    }

    /// <summary>
    /// Translates a key into the current language.
    /// </summary>
    /// <param name="language">The specific language to prioritize.</param>
    /// <param name="key">The string id to find.</param>
    /// <param name="fallback">Fallback string to use if no translation is found.</param>
    /// <returns>A <see cref="string"/> based on the key provided.</returns>
    public static string Get(ChaosLanguage language, string key, string fallback = "")
    {
        var text = Locale.GetValueOrDefault(language)?.GetValueOrDefault(key);

        if (language != ChaosLanguage.English)
            text ??= Locale.GetValueOrDefault(ChaosLanguage.English)?.GetValueOrDefault(key);

        return text ?? fallback;
    }

    /// <inheritdoc cref="GetParsed(ChaosLanguage, string, Dictionary{string, string}, string)"/>
    public static string GetParsed(
        string key,
        Dictionary<string, string> parseList,
        string fallback = "")
    {
        return GetParsed(CurrentLanguage, key, parseList, string.IsNullOrEmpty(fallback) ? key : fallback);
    }

    /// <inheritdoc cref="GetParsed(ChaosLanguage, string, ValueTuple{string, string}[], string)"/>
    public static string GetParsed(
        string key,
        (string, string)[] parseList,
        string fallback = "")
    {
        return GetParsed(CurrentLanguage, key, parseList, string.IsNullOrEmpty(fallback) ? key : fallback);
    }

    /// <summary>
    /// Translates a key into the current language.
    /// </summary>
    /// <param name="language">The specific language to prioritize.</param>
    /// <param name="key">The string id to find.</param>
    /// <param name="parseList">List of keys to change into other text.</param>
    /// <param name="fallback">Fallback string to use if no translation is found.</param>
    /// <returns>A <see cref="string"/> based on the key provided.</returns>
    public static string GetParsed(
        ChaosLanguage language,
        string key,
        Dictionary<string, string> parseList,
        string fallback = "")
    {
        var text = Get(language, key, fallback);

        foreach (var (toReplace, value) in parseList)
        {
            text = text.Replace(toReplace, value);
        }

        return text;
    }

    /// <summary>
    /// Translates a key into the current language.
    /// </summary>
    /// <param name="language">The specific language to prioritize.</param>
    /// <param name="key">The string id to find.</param>
    /// <param name="parseList">List of keys to change into other text.</param>
    /// <param name="fallback">Fallback string to use if no translation is found.</param>
    /// <returns>A <see cref="string"/> based on the key provided.</returns>
    public static string GetParsed(
        ChaosLanguage language,
        string key,
        (string, string)[] parseList,
        string fallback = "")
    {
        var text = Get(language, key, fallback);

        foreach (var (toReplace, value) in parseList)
        {
            text = text.Replace(toReplace, value);
        }

        return text;
    }

    /// <summary>
    /// Builds a formatted translation ID string using a mod ID, a specific ID part, and a suffix.
    /// </summary>
    /// <param name="modId">The mod GUID.</param>
    /// <param name="idPart">The core part of the ID. If it starts with '#', the character is stripped.</param>
    /// <param name="suffix">The suffix to append to the ID.</param>
    /// <returns>A formatted translation ID <see cref="string"/>.</returns>
    public static string BuildTranslationId(string modId, string idPart, string suffix)
    {
        return idPart.StartsWith('#') ? idPart[1..] : $"{modId}.{idPart}.{suffix}";
    }

    /// <inheritdoc cref="BuildTranslationId(string, string, string)"/>
    public static string BuildTranslationId(string modId, string idPart)
    {
        return idPart.StartsWith('#') ? idPart[1..] : $"{modId}.{idPart}";
    }

    private static string GetModLangDir(string modGuid)
    {
        return Path.Combine(Application.persistentDataPath, LangDirectory, modGuid);
    }

    /// <summary>
    /// Retrieves the <see cref="StringNames"/> value for a given locale string name, creating and registering a new one if it does not already exist.
    /// </summary>
    /// <param name="name">The name of the locale string.</param>
    /// <returns>The corresponding <see cref="StringNames"/> value.</returns>
    public static StringNames GetOrCreateLocaleString(string name)
    {
        if (RegisteredStringNames.TryGetValue(name, out var stringName))
        {
            return stringName;
        }

        var newString = CustomStringName.CreateAndRegister(name);
        RegisteredStringNames.Add(name, newString);
        StringNamesLookup.Add(newString, name);
        return newString;
    }

    /// <summary>
    /// Loads external locale XML files by checking predefined directories, including the plugin path, BepInEx root, game root, and registered mod directories.
    /// </summary>
    public static void LoadExternalLocale()
    {
        CheckExternalDirectory("chaos.api", BepInEx.Paths.PluginPath);
        CheckExternalDirectory("chaos.api", BepInEx.Paths.BepInExRootPath);
        CheckExternalDirectory("chaos.api", BepInEx.Paths.GameRootPath);
        foreach (var mod in RegisteredModIds)
        {
            CheckExternalDirectory(mod, GetModLangDir(mod));
        }
    }

    /// <summary>
    /// Checks a specific directory for XML language files and parses their contents into the <see cref="Locale"/> dictionary.
    /// </summary>
    /// <param name="modGuid">The mod GUID associated with the directory.</param>
    /// <param name="dir">The directory path to search for XML files.</param>
    public static void CheckExternalDirectory(string modGuid, string dir)
    {
        Directory.CreateDirectory(dir);

        foreach (var filePath in Directory.GetFiles(dir, "*.xml"))
        {
            var fileName = Path.GetFileNameWithoutExtension(filePath);

            if (!ReverseLangLookup.TryGetValue(fileName, out var lang))
            {
                continue;
            }

            try
            {
                Locale.TryAdd(lang, []);
                using var fileStream = File.OpenRead(filePath);
                ParseXmlFile(fileStream, lang, false);
            }
            catch (Exception e)
            {
                Error($"Failed to load external translation {filePath} for mod {modGuid}: {e.Message}");
            }
        }
    }

    private static void LoadInternalStrings(Assembly assembly, string modGuid)
    {
        LoadInternalStrings(assembly, assembly.GetName().Name!, modGuid);
    }

    private static void LoadInternalStrings(Assembly assembly, string internalName, string modGuid)
    {
        var resourcePrefix = $"{internalName}.Resources.Locale.";

        RegisteredModIds.Add(modGuid);

        var atLeastOneLoaded = false;

        foreach (var (lang, name) in LangList)
        {
            using var resourceStream = assembly.GetManifestResourceStream(resourcePrefix + name + ".xml");

            if (resourceStream == null)
            {
                // Silently skipped
                continue;
            }

            try
            {
                Locale.TryAdd(lang, []);
                ParseXmlFile(resourceStream, lang, true);
                atLeastOneLoaded = true;
            }
            catch (Exception e)
            {
                Error($"Failed to load translation {resourcePrefix}{name}: {e.Message}");
            }
        }

        if (!atLeastOneLoaded)
        {
            Error($"No internal strings were found for {internalName}!");
        }
    }

    /// <summary>
    /// Parses the provided xml file into translation keys and values and registers them to the locale manager.
    /// </summary>
    /// <param name="xmlContent">The xml file being parsed.</param>
    /// <param name="language">The language that the xml file corresponds to.</param>
    /// <param name="loadingInternal">Flag that indicates if the xml being parsed is internal or not.</param>
    public static void ParseXmlFile(string xmlContent, ChaosLanguage language, bool loadingInternal)
    {
        using var stringReader = new StringReader(xmlContent);
        using var xmlReader = XmlReader.Create(stringReader);
        ParseXml(xmlReader, language, loadingInternal);
    }

    /// <summary>
    /// Parses the provided xml stream into translation keys and values and registers them to the locale manager.
    /// </summary>
    /// <param name="xmlStream">The stream to the xml content.</param>
    /// <param name="language">The language that the xml file corresponds to.</param>
    /// <param name="loadingInternal">Flag that indicates if the xml being parsed is internal or not.</param>
    public static void ParseXmlFile(Stream xmlStream, ChaosLanguage language, bool loadingInternal)
    {
        using var reader = XmlReader.Create(xmlStream);
        ParseXml(reader, language, loadingInternal);
    }

    private static void ParseXml(XmlReader reader, ChaosLanguage language, bool loadingInternal)
    {
        var dict = Locale[language];
        var total = 0;

        var pendingRefs = new Dictionary<string, string>();

        try
        {
            while (reader.ReadToFollowing("string"))
            {
                var name = reader.GetAttribute("name");

                if (string.IsNullOrEmpty(name))
                    continue;

                if (loadingInternal && dict.ContainsKey(name))
                {
                    Error($"String for \"{name}\" in {language} was overwritten by a duplicate!");
                }

                var value = reader.ReadElementContentAsString();

                if (value.StartsWith(RefPrefix, StringComparison.Ordinal))
                {
                    pendingRefs[name] = value[RefPrefix.Length..];
                }
                else
                {
                    value = value.Replace('[', '<')
                        .Replace(']', '>')
                        .Replace("<nl>", "\n")
                        .Replace("<and>", "&");

                    dict[name] = value;
                    total++;
                }
            }

            foreach (var unresolved in pendingRefs)
            {
                var originalKey = unresolved.Key;
                var currentTarget = unresolved.Value;
                var depth = 0;
                var resolved = false;

                while (depth < MaxDepth)
                {
                    if (dict.TryGetValue(currentTarget, out var resolvedValue))
                    {
                        dict[originalKey] = resolvedValue;
                        total++;
                        resolved = true;
                        break;
                    }

                    if (pendingRefs.TryGetValue(currentTarget, out var nextTarget))
                    {
                        currentTarget = nextTarget;
                        depth++;
                    }
                    else
                    {
                        Error($"Translation reference '{unresolved.Value}' for '{originalKey}' not found.");
                        break;
                    }
                }

                if (!resolved && depth >= MaxDepth)
                {
                    Error($"Circular translation reference or max depth exceeded for '{originalKey}'.");
                }
            }

            Info($"Loaded {language.ToDisplayString()} translation with ({total} keys)");
        }
        catch (XmlException ex)
        {
            Error($"XML parsing error: {ex.Message}");
        }
    }
}
