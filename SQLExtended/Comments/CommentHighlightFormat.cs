using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Comments
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = CommentClassifications.Highlight)]
    [Name(CommentClassifications.Highlight)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class CommentHighlightFormat() : CommentFormatDefinition("SQLExtended Comment (* highlight)", Color.FromRgb(0x3F, 0xA4, 0x6A));
}
