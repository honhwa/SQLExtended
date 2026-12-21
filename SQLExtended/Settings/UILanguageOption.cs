namespace SQLExtended.Settings;

/// <summary>
/// The language of the extension's captions. <see cref="Auto"/> follows the SSMS UI language pack, which is
/// the behaviour before this setting existed; the other two override it.
/// </summary>
public enum UILanguageOption
{
    Auto,
    English,
    SimplifiedChinese,
}

public static class UILanguageOptionExtensions
{
    /// <summary>The value <c>Loc.SetLanguage</c> understands. Auto is resolved from the shell culture there.</summary>
    public static string ToCatalogueLanguage(this UILanguageOption option) => option switch
    {
        UILanguageOption.English => "en",
        UILanguageOption.SimplifiedChinese => "zh-CN",
        _ => "auto",
    };
}
