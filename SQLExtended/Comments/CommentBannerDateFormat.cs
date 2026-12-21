using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Comments
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = CommentClassifications.BannerDate)]
    [Name(CommentClassifications.BannerDate)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class CommentBannerDateFormat() : CommentFormatDefinition("SQLExtended Comment (banner date)", Color.FromRgb(0xB5, 0xCE, 0xA8));
}
