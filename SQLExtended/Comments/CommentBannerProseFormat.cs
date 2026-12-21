using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Comments
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = CommentClassifications.BannerProse)]
    [Name(CommentClassifications.BannerProse)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class CommentBannerProseFormat() : CommentFormatDefinition("SQLExtended Comment (banner prose)", Color.FromRgb(0xA8, 0xA8, 0xA8));
}
