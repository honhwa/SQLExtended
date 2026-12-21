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
