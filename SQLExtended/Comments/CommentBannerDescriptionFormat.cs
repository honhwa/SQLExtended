using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Comments
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = CommentClassifications.BannerDescription)]
    [Name(CommentClassifications.BannerDescription)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class CommentBannerDescriptionFormat() : CommentFormatDefinition("SQLExtended Comment (banner description)", Color.FromRgb(0xC4, 0xA4, 0x84));
}
