using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Comments
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = CommentClassifications.BannerAuthor)]
    [Name(CommentClassifications.BannerAuthor)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class CommentBannerAuthorFormat() : CommentFormatDefinition("SQLExtended Comment (banner author)", Color.FromRgb(0x4E, 0xC9, 0xB0));
}
