using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Rainbow;

/// <summary>
/// The classification type names the rainbow tagger emits, and the colours SSMS starts them at.
///
/// <para>Every format definition is <see cref="UserVisibleAttribute"/>, so all eight appear under
/// <b>Tools → Options → Environment → Fonts and Colors</b> and the user can recolour them there —
/// which is why this feature ships no colour picker of its own.</para>
///
/// <para><b>The <see cref="OrderAttribute"/> is load-bearing.</b> SSMS classifies editor punctuation
/// itself, and without ordering after <see cref="Priority.High"/> the built-in colour can win: the
/// extension then loads, composes and scans correctly while nothing on screen changes colour, with
/// nothing anywhere saying why.</para>
/// </summary>
internal static class RainbowClassifications
{
    public const string Prefix = "SQLExtended.Rainbow.";

    public const string Level1 = Prefix + "Level1";
    public const string Level2 = Prefix + "Level2";
    public const string Level3 = Prefix + "Level3";
    public const string Level4 = Prefix + "Level4";
    public const string Level5 = Prefix + "Level5";
    public const string Level6 = Prefix + "Level6";
    public const string Level7 = Prefix + "Level7";
    public const string Unmatched = Prefix + "Unmatched";

    /// <summary>Level names by palette index. Length is <see cref="RainbowPairScanner.MaxSupportedLevels"/>.</summary>
    public static readonly string[] LevelNames = [Level1, Level2, Level3, Level4, Level5, Level6, Level7];

#pragma warning disable CS0649 // fields are never assigned — MEF exports them by attribute, which is the documented pattern
    [Export(typeof(ClassificationTypeDefinition))]
    [Name(Level1)]
    internal static ClassificationTypeDefinition Level1Type;

    [Export(typeof(ClassificationTypeDefinition))]
    [Name(Level2)]
    internal static ClassificationTypeDefinition Level2Type;

    [Export(typeof(ClassificationTypeDefinition))]
    [Name(Level3)]
    internal static ClassificationTypeDefinition Level3Type;

    [Export(typeof(ClassificationTypeDefinition))]
    [Name(Level4)]
    internal static ClassificationTypeDefinition Level4Type;

    [Export(typeof(ClassificationTypeDefinition))]
    [Name(Level5)]
    internal static ClassificationTypeDefinition Level5Type;

    [Export(typeof(ClassificationTypeDefinition))]
    [Name(Level6)]
    internal static ClassificationTypeDefinition Level6Type;

    [Export(typeof(ClassificationTypeDefinition))]
    [Name(Level7)]
    internal static ClassificationTypeDefinition Level7Type;

    [Export(typeof(ClassificationTypeDefinition))]
    [Name(Unmatched)]
    internal static ClassificationTypeDefinition UnmatchedType;
#pragma warning restore CS0649
}
