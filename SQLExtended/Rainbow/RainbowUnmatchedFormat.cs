using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;
using System.Windows.Media;

namespace SQLExtended.Rainbow
{

    /// <summary>
    /// The half-typed state. A script gains and loses unmatched parentheses on almost every keystroke, so
    /// this is deliberately quiet — a foreground tint and nothing else. Anything louder (a background, a
    /// squiggle) makes ordinary typing flash.
    /// </summary>
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = RainbowClassifications.Unmatched)]
    [Name(RainbowClassifications.Unmatched)]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class RainbowUnmatchedFormat() : RainbowFormatDefinition("SQLExtended Rainbow Parenthesis (unmatched)", Color.FromRgb(0xE0, 0x52, 0x52));
}
