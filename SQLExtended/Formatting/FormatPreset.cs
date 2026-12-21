using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.Formatting
{

    /// <summary>
    /// A named set of formatting rules for Format With… (issue #8), saved in <c>SQLExtendedSettings.FormatPresets</c>.
    /// <see cref="FullFormat"/> is the whole formatter; every other switch is a rule that can be applied on its own.
    /// </summary>
    public sealed class FormatPreset
    {
        public string Name { get; set; } = "";

        /// <summary>Everything Format SQL does, with the active formatter profile. Runs before the rules below.</summary>
        public bool FullFormat { get; set; }

        /// <summary>Reserved keywords. <see cref="CasingOption.Unchanged"/> means the rule is off.</summary>
        public CasingOption KeywordCase { get; set; } = CasingOption.Unchanged;

        /// <summary>Built-in function names (where called). <see cref="CasingOption.Unchanged"/> means the rule is off.</summary>
        public CasingOption FunctionCase { get; set; } = CasingOption.Unchanged;

        public IndentConversion Indentation { get; set; } = IndentConversion.Unchanged;

        /// <summary><c>[Name]</c> → <c>Name</c> where the brackets are not needed.</summary>
        public bool RemoveBrackets { get; set; }

        /// <summary><c>LEFT OUTER JOIN</c> → <c>LEFT JOIN</c> (and RIGHT, FULL).</summary>
        public bool ShortJoinKeywords { get; set; }

        /// <summary>A semicolon at the end of every statement that lacks one. Needs the text to parse.</summary>
        public bool AddSemicolons { get; set; }

        public bool TrimTrailingWhitespace { get; set; }

        public bool IsEmpty =>
            !FullFormat && KeywordCase == CasingOption.Unchanged && FunctionCase == CasingOption.Unchanged && Indentation == IndentConversion.Unchanged
            && !RemoveBrackets && !ShortJoinKeywords && !AddSemicolons && !TrimTrailingWhitespace;

        public FormatPreset Clone() => (FormatPreset)MemberwiseClone();

        /// <summary>The presets offered until the user saves their own — the two the issue names.</summary>
        public static List<FormatPreset> Defaults() => new()
    {
        new() { Name = "Casing only", KeywordCase = CasingOption.Upper, FunctionCase = CasingOption.Upper },
        new() { Name = "Full format", FullFormat = true },
    };
    }
}
