using System;

namespace SQLExtended.Monitoring.Performance
{

    /// <summary>One name/value fact about the instance, for the Server info tab's grid.</summary>
    internal sealed class PerfServerPropertyRow : PerfRowBase
    {
        public string Key => Group + "|" + Name;

        public string Group { get; set; }
        public string Name { get; set; }

        private string _value; public string Value { get => _value; set => Set(ref _value, value); }
        private string _hint; public string Hint { get => _hint; set => Set(ref _hint, value); }

        /// <summary>Tints the row. Reserved for settings that are worth a second look, not for anything unusual.</summary>
        private bool _isWarning; public bool IsWarning { get => _isWarning; set => Set(ref _isWarning, value); }
    }
}
