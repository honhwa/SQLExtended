using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Comments
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = CommentClassifications.BannerColumnHeader)]
    [Name(CommentClassifications.BannerColumnHeader)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class CommentBannerColumnHeaderFormat() : CommentFormatDefinition("SQLExtended Comment (banner column header)", Color.FromRgb(0x7A, 0x9E, 0x6E));
}
