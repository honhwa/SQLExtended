using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Comments
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = CommentClassifications.BannerSection)]
    [Name(CommentClassifications.BannerSection)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class CommentBannerSectionFormat() : CommentFormatDefinition("SQLExtended Comment (banner section)", Color.FromRgb(0xC5, 0x86, 0xC0), bold: true);
}
