using System;

namespace SQLExtended.Settings
{

    /// <summary>
    /// Language selection for the statistics parser. Mirrors the languages the vendored parser core supports
    /// (see <c>StatisticsParser.Core.Parsing.ParserLanguage</c>), plus auto-detection.
    /// </summary>
    public enum StatisticsLanguageOption
    {
        Auto,
        English,
        Spanish,
        Italian
    }
}
