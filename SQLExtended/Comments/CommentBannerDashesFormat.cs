using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Comments
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = CommentClassifications.BannerDashes)]
    [Name(CommentClassifications.BannerDashes)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class CommentBannerDashesFormat() : CommentFormatDefinition("SQLExtended Comment (banner dashes)", Color.FromRgb(0x3A, 0x3A, 0x3A));
}
