using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Comments
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = CommentClassifications.BannerPunctuation)]
    [Name(CommentClassifications.BannerPunctuation)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class CommentBannerPunctuationFormat() : CommentFormatDefinition("SQLExtended Comment (banner punctuation)", Color.FromRgb(0x6A, 0x6A, 0x6A));
}
