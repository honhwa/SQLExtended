using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Comments
{

    /// <summary>The only bold tag: a todo is the one asking to be acted on rather than read past.</summary>
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = CommentClassifications.Task)]
    [Name(CommentClassifications.Task)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class CommentTaskFormat() : CommentFormatDefinition("SQLExtended Comment (todo)", Color.FromRgb(0xD8, 0xA4, 0x00), bold: true);
}
