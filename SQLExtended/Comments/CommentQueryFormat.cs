using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Comments
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = CommentClassifications.Query)]
    [Name(CommentClassifications.Query)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class CommentQueryFormat() : CommentFormatDefinition("SQLExtended Comment (? query)", Color.FromRgb(0x4F, 0xA6, 0xE8));
}
