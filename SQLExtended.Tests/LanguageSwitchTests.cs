using System;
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
}
