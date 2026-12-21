using System;
using System.Linq;

namespace SQLExtended.ScriptCast
{

    /// <summary>A line for the Messages tab: an informational message, a row count, or an error, from one database.</summary>
    internal sealed class CastMessage
    {
        public DateTime Time { get; set; } = DateTime.Now;
        public string Server { get; set; }
        public string Database { get; set; }
        public string Text { get; set; }
        public bool IsError { get; set; }
        public string TimeText => Time.ToString("HH:mm:ss.fff");
        public string OneLine => (Text ?? "").Replace("\r\n", " ").Replace('\n', ' ');
    }
}
