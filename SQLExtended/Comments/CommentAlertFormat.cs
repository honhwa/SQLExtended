using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Comments
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = CommentClassifications.Alert)]
    [Name(CommentClassifications.Alert)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class CommentAlertFormat() : CommentFormatDefinition("SQLExtended Comment (! alert)", Color.FromRgb(0xE0, 0x52, 0x52));
}
