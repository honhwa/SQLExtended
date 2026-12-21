using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Rainbow
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = RainbowClassifications.Level3)]
    [Name(RainbowClassifications.Level3)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class RainbowLevel3Format() : RainbowFormatDefinition("SQLExtended Rainbow Parenthesis 3", Color.FromRgb(0x4F, 0xA6, 0xE8));
}
