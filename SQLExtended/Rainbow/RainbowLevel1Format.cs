using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Rainbow
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = RainbowClassifications.Level1)]
    [Name(RainbowClassifications.Level1)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class RainbowLevel1Format() : RainbowFormatDefinition("SQLExtended Rainbow Parenthesis 1", Color.FromRgb(0xD8, 0xA4, 0x00));
}
