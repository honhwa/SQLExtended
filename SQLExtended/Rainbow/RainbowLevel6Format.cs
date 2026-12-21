using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Rainbow
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = RainbowClassifications.Level6)]
    [Name(RainbowClassifications.Level6)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class RainbowLevel6Format() : RainbowFormatDefinition("SQLExtended Rainbow Parenthesis 6", Color.FromRgb(0x2E, 0xA9, 0xA3));
}
