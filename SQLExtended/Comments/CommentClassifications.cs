using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Comments;

/// <summary>
/// The classification type names the comment tagger emits, and the colours SSMS starts them at.
///
/// <para>Every format definition is <see cref="UserVisibleAttribute"/>, so all sixteen appear under
/// <b>Tools → Options → Environment → Fonts and Colors</b> and can be recoloured there by hand. The colours
/// below are only the <em>starting</em> values: <c>CommentThemeApplier</c> writes a whole scheme over them,
/// which is how a scheme can be switched at all — once SSMS has a stored value for a classification, that
/// value wins over anything a format definition declares.</para>
///
/// <para><b>The <see cref="OrderAttribute"/> is load-bearing, and more so here than for the parentheses.</b>
/// SSMS definitely classifies comments already, so without ordering after <see cref="Priority.High"/> the
/// built-in comment colour wins: the extension then loads, composes and scans correctly while nothing on
/// screen changes, with nothing anywhere saying why.</para>
/// </summary>
internal static class CommentClassifications
{
    public const string Prefix = "SQLExtended.Comment.";

    public const string Alert = Prefix + "Alert";
    public const string Query = Prefix + "Query";
    public const string Task = Prefix + "Task";
    public const string Highlight = Prefix + "Highlight";
    public const string BannerRule = Prefix + "BannerRule";
    public const string BannerPrefix = Prefix + "BannerPrefix";
    public const string BannerLabel = Prefix + "BannerLabel";
    public const string BannerPunctuation = Prefix + "BannerPunctuation";
    public const string BannerProse = Prefix + "BannerProse";
    public const string BannerSection = Prefix + "BannerSection";
    public const string BannerColumnHeader = Prefix + "BannerColumnHeader";
    public const string BannerDashes = Prefix + "BannerDashes";
    public const string BannerDate = Prefix + "BannerDate";
    public const string BannerAuthor = Prefix + "BannerAuthor";
    public const string BannerTicket = Prefix + "BannerTicket";
    public const string BannerDescription = Prefix + "BannerDescription";

    /// <summary>
    /// All sixteen, <b>in <see cref="CommentMarkKind"/> order</b>, so the tagger and every palette can index
    /// straight into them. A name out of order silently paints every role after it the wrong colour.
    /// </summary>
    public static readonly string[] AllNames =
    [
        Alert, Query, Task, Highlight,
        BannerRule, BannerPrefix, BannerLabel, BannerPunctuation, BannerProse, BannerSection,
        BannerColumnHeader, BannerDashes, BannerDate, BannerAuthor, BannerTicket, BannerDescription
    ];

    /// <summary>Classification name for a scanned mark.</summary>
    public static string NameOf(CommentMarkKind kind) => AllNames[(int)kind];

#pragma warning disable CS0649 // fields are never assigned — MEF exports them by attribute, which is the documented pattern
    [Export(typeof(ClassificationTypeDefinition))] [Name(Alert)] internal static ClassificationTypeDefinition AlertType;
    [Export(typeof(ClassificationTypeDefinition))] [Name(Query)] internal static ClassificationTypeDefinition QueryType;
    [Export(typeof(ClassificationTypeDefinition))] [Name(Task)] internal static ClassificationTypeDefinition TaskType;
    [Export(typeof(ClassificationTypeDefinition))] [Name(Highlight)] internal static ClassificationTypeDefinition HighlightType;
    [Export(typeof(ClassificationTypeDefinition))] [Name(BannerRule)] internal static ClassificationTypeDefinition BannerRuleType;
    [Export(typeof(ClassificationTypeDefinition))] [Name(BannerPrefix)] internal static ClassificationTypeDefinition BannerPrefixType;
    [Export(typeof(ClassificationTypeDefinition))] [Name(BannerLabel)] internal static ClassificationTypeDefinition BannerLabelType;
    [Export(typeof(ClassificationTypeDefinition))] [Name(BannerPunctuation)] internal static ClassificationTypeDefinition BannerPunctuationType;
    [Export(typeof(ClassificationTypeDefinition))] [Name(BannerProse)] internal static ClassificationTypeDefinition BannerProseType;
    [Export(typeof(ClassificationTypeDefinition))] [Name(BannerSection)] internal static ClassificationTypeDefinition BannerSectionType;
    [Export(typeof(ClassificationTypeDefinition))] [Name(BannerColumnHeader)] internal static ClassificationTypeDefinition BannerColumnHeaderType;
    [Export(typeof(ClassificationTypeDefinition))] [Name(BannerDashes)] internal static ClassificationTypeDefinition BannerDashesType;
    [Export(typeof(ClassificationTypeDefinition))] [Name(BannerDate)] internal static ClassificationTypeDefinition BannerDateType;
    [Export(typeof(ClassificationTypeDefinition))] [Name(BannerAuthor)] internal static ClassificationTypeDefinition BannerAuthorType;
    [Export(typeof(ClassificationTypeDefinition))] [Name(BannerTicket)] internal static ClassificationTypeDefinition BannerTicketType;
    [Export(typeof(ClassificationTypeDefinition))] [Name(BannerDescription)] internal static ClassificationTypeDefinition BannerDescriptionType;
#pragma warning restore CS0649
}
