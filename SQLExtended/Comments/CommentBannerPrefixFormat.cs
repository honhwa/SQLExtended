using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Comments
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = CommentClassifications.BannerPrefix)]
    [Name(CommentClassifications.BannerPrefix)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class CommentBannerPrefixFormat() : CommentFormatDefinition("SQLExtended Comment (banner prefix)", Color.FromRgb(0x3A, 0x3A, 0x3A));
}
