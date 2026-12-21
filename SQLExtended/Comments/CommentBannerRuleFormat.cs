using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Comments
{

    // --- banner roles ---

    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = CommentClassifications.BannerRule)]
    [Name(CommentClassifications.BannerRule)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class CommentBannerRuleFormat() : CommentFormatDefinition("SQLExtended Comment (banner rule)", Color.FromRgb(0x3A, 0x3A, 0x3A));
}
