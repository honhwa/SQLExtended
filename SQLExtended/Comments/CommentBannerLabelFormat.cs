using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Comments
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = CommentClassifications.BannerLabel)]
    [Name(CommentClassifications.BannerLabel)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class CommentBannerLabelFormat() : CommentFormatDefinition("SQLExtended Comment (banner label)", Color.FromRgb(0xC5, 0x86, 0xC0), bold: true);
}
