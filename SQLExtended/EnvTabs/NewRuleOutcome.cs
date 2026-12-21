using System;
using System.Linq;

namespace SQLExtended.EnvTabs
{

    /// <summary>What the user chose when offered a rule for an unmapped connection.</summary>
    public enum NewRuleOutcome
    {
        Create,
        NotNow,
        Never,
    }
}
