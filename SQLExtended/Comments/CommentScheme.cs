using System;

namespace SQLExtended.Comments
{

    /// <summary>The colour schemes this feature ships. Stored in settings by name, so the order here is free to change.</summary>
    public enum CommentScheme
    {
        /// <summary>Borders drop to near-background so the outline reads as texture. The most readable, and the busiest.</summary>
        StructuralFade,

        /// <summary>The block stays classic comment green; only the change rows get column tints. Lowest clash risk.</summary>
        LedgerColumns,

        /// <summary>One hue at four luminance steps. The most native-looking, and the weakest differentiation.</summary>
        MonochromeRamp,

        /// <summary>Borrows the language's own token colours. Familiar, but makes comments look executable at a glance.</summary>
        SemanticMirror,

        /// <summary>Warmer accents against a receded green box. Designed around a background fill this does not paint — see the notes.</summary>
        TintedBanner
    }
}
