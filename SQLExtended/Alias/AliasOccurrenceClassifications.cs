using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Alias;

/// <summary>Classification emitted for every occurrence of the alias under the caret.</summary>
internal static class AliasOccurrenceClassifications
{
    public const string Occurrence = "SQLExtended.Alias.Occurrence";

#pragma warning disable CS0649
    [Export(typeof(ClassificationTypeDefinition))]
    [Name(Occurrence)]
    internal static ClassificationTypeDefinition OccurrenceType;
#pragma warning restore CS0649
}

/// <summary>
/// A restrained highlight — a soft background rather than a bold foreground, so a word with many uses
/// reads as "these belong together" without shouting. User-visible so it can be recoloured in Fonts and Colors.
/// </summary>
[Export(typeof(EditorFormatDefinition))]
[ClassificationType(ClassificationTypeNames = AliasOccurrenceClassifications.Occurrence)]
[Name(AliasOccurrenceClassifications.Occurrence)]
[UserVisible(true)]
[Order(After = Priority.High)]
internal sealed class AliasOccurrenceFormat : ClassificationFormatDefinition
{
    public AliasOccurrenceFormat()
    {
        DisplayName = "SQLExtended Alias Occurrence";
        BackgroundColor = Color.FromArgb(0x38, 0x9C, 0xA6, 0xB4);
    }
}
