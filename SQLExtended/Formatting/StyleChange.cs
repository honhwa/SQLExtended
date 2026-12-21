using System;
using System.Linq;

namespace SQLExtended.Formatting
{

    /// <summary>One option the learner would change, with the evidence it found in the sample.</summary>
    public sealed class StyleChange
    {
        public string Option { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public int ForCount { get; set; }
        public int AgainstCount { get; set; }
        public string Example { get; set; }
    }
}
