using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Comments
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = CommentClassifications.BannerTicket)]
    [Name(CommentClassifications.BannerTicket)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class CommentBannerTicketFormat() : CommentFormatDefinition("SQLExtended Comment (banner ticket)", Color.FromRgb(0x6A, 0x6A, 0x6A));
}
