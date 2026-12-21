using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using SQLExtended.Localization;
using SQLExtended.Settings;
using Xunit;

namespace SQLExtended.Tests;

/// <summary>
/// RED tests for the user-selectable language: a switch must change the catalogue at runtime, notify listeners,
/// keep key-by-key fallback to English, and survive being switched back.
/// </summary>
public sealed class LanguageSwitchTests
{
    [Fact]
    public void Switching_to_chinese_translates_and_falls_back_to_english()
    {
        string original = Loc.Instance.Language;
        try
        {
            Loc.SetLanguage(Loc.English);
            Assert.Equal("SQL History", Loc.T("SQL History"));

            Loc.SetLanguage(Loc.SimplifiedChinese);
            Assert.Equal("SQL 历史记录", Loc.T("SQL History"));
            Assert.Equal("SQLExtended for SSMS 设置", Loc.T("SQLExtended for SSMS Settings"));
            Assert.Equal("常规", Loc.T("General"));
            // A key with no Chinese entry stays readable in English rather than showing a key or a blank.
            Assert.Equal("A caption that is not translated", Loc.T("A caption that is not translated"));
            // SQL keywords and snippet tokens are data, not captions, and are deliberately left alone.
            Assert.Equal("$date$", Loc.T("$date$"));
        }
        finally
        {
            Loc.SetLanguage(original);
        }
    }

    [Fact]
    public void Switching_language_raises_the_change_event()
    {
        string original = Loc.Instance.Language;
        int raised = 0;
        EventHandler handler = (_, _) => raised++;
        Loc.LanguageChanged += handler;
        try
        {
            Loc.SetLanguage(Loc.SimplifiedChinese);
            Assert.True(raised > 0, "LanguageChanged was not raised on a language switch.");
        }
        finally
        {
            Loc.LanguageChanged -= handler;
            Loc.SetLanguage(original);
        }
    }

    [Fact]
    public void Auto_resolves_from_the_shell_ui_culture()
    {
        string original = Loc.Instance.Language;
        try
        {
            Loc.SetLanguage(SQLExtended.Settings.UILanguageOption.Auto.ToCatalogueLanguage());
            Assert.Equal(Loc.Normalize(System.Globalization.CultureInfo.CurrentUICulture.Name), Loc.Instance.Language);
        }
        finally
        {
            Loc.SetLanguage(original);
        }
    }

    [Theory]
    [InlineData(SQLExtended.Settings.UILanguageOption.Auto, "auto")]
    [InlineData(SQLExtended.Settings.UILanguageOption.English, "en")]
    [InlineData(SQLExtended.Settings.UILanguageOption.SimplifiedChinese, "zh-CN")]
    public void Each_language_option_maps_to_a_catalogue_language(SQLExtended.Settings.UILanguageOption option, string expected) =>
        Assert.Equal(expected, option.ToCatalogueLanguage());

    /// <summary>
    /// The settings dialog has no loc:Loc keys in its XAML; it translates its attributes by looking the English
    /// text up in the catalogue at runtime. A caption missing from the map silently stays English, which is how
    /// the whole dialog came to stay in English, so every display attribute has to resolve to a translation.
    /// </summary>
    [Fact]
    public void Every_settings_dialog_caption_translates_to_chinese()
    {
        string root = AppContext.BaseDirectory;
        while (root != null && !File.Exists(Path.Combine(root, "SQLExtended.slnx")))
            root = Path.GetDirectoryName(root.TrimEnd(Path.DirectorySeparatorChar));
        Assert.NotNull(root);

        string xaml = File.ReadAllText(Path.Combine(root, "SQLExtended", "Settings", "SQLExtendedSettingsDialog.xaml"));
        MatchCollection attributes = Regex.Matches(
            xaml, "\\b(?:Text|Content|Header|ToolTip|Title|Watermark|Label)=\"(?<value>[^\"]*)\"");

        // Product names and SQL keywords the Chinese SSMS UI also leaves in English, plus numeric choices.
        var keptInEnglish = new HashSet<string>(StringComparer.Ordinal)
        {
            "English", "IntelliSense", "SQLExtended", "ScriptCast",
            "CREATE", "ALTER", "CREATE OR ALTER",
        };

        var untranslated = new List<string>();
        string original = Loc.Instance.Language;
        try
        {
            Loc.SetLanguage(Loc.SimplifiedChinese);
            foreach (Match attribute in attributes)
            {
                string value = WebUtility.HtmlDecode(attribute.Groups["value"].Value);
                if (value.Length == 0 || value.StartsWith("{", StringComparison.Ordinal)) continue;
                if (keptInEnglish.Contains(value) || Regex.IsMatch(value, @"^(?:\d+|\$[a-z]+\$$)$")) continue;
                if (string.Equals(Loc.T(value), value, StringComparison.Ordinal)) untranslated.Add(value);
            }
        }
        finally
        {
            Loc.SetLanguage(original);
        }

        Assert.True(untranslated.Count == 0, "settings dialog captions with no Chinese translation:\n  " + string.Join("\n  ", untranslated));
    }
}
