using System;
using System.Linq;

namespace SQLExtended.EnvTabs
{
    public readonly struct NewRuleResult
    {
        public NewRuleResult(NewRuleOutcome outcome, EnvTabRule rule)
        {
            Outcome = outcome;
            Rule = rule;
        }

        public NewRuleOutcome Outcome { get; }
        public EnvTabRule Rule { get; }
    }
}
