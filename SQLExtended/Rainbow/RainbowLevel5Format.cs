using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Rainbow
{
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = RainbowClassifications.Level5)]
    [Name(RainbowClassifications.Level5)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class RainbowLevel5Format() : RainbowFormatDefinition("SQLExtended Rainbow Parenthesis 5", Color.FromRgb(0xE8, 0x73, 0x5A));
}
