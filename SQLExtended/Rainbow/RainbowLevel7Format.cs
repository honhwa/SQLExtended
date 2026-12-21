using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Rainbow
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = RainbowClassifications.Level7)]
    [Name(RainbowClassifications.Level7)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class RainbowLevel7Format() : RainbowFormatDefinition("SQLExtended Rainbow Parenthesis 7", Color.FromRgb(0xE0, 0x70, 0xB0));
}
