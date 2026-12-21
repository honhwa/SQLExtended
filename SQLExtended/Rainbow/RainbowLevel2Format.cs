using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Rainbow
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = RainbowClassifications.Level2)]
    [Name(RainbowClassifications.Level2)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class RainbowLevel2Format() : RainbowFormatDefinition("SQLExtended Rainbow Parenthesis 2", Color.FromRgb(0xB6, 0x75, 0xE0));
}
