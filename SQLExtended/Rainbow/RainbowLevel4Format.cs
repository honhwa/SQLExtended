using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Rainbow
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = RainbowClassifications.Level4)]
    [Name(RainbowClassifications.Level4)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class RainbowLevel4Format() : RainbowFormatDefinition("SQLExtended Rainbow Parenthesis 4", Color.FromRgb(0x3F, 0xA4, 0x6A));
}
