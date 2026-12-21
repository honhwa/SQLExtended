using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;

namespace SQLExtended.Diagnostics
{

    /// <summary>
    /// One line of the session log. Held by <see cref="DiagnosticLogBuffer"/> and bound directly by the
    /// Diagnostics tab, which is why it raises <see cref="PropertyChanged"/>: a repeat updates an entry that
    /// is already on screen rather than adding another.
    ///
    /// <para><b>Repeats are counted, not appended.</b> The things that log here are on timers — the schema
    /// cache refreshes every few minutes, the monitoring dashboards poll every five seconds, completion runs
    /// per keystroke — so a server that is refusing connections produces the same line indefinitely. Left
    /// uncollapsed it pushes everything that came before it out of the ring within a minute or two, which is
    /// exactly the part worth reading. Both ends of the run are kept (<see cref="FirstSeen"/> /
    /// <see cref="LastSeen"/>) so the collapse never hides when it started.</para>
    ///
    /// <para>WPF marshals <see cref="PropertyChanged"/> for a single property onto the dispatcher itself, so
    /// <see cref="Repeat"/> is safe to call from the poll thread that logged. Collection changes are not —
    /// see the dispatcher hop in the Diagnostics tab.</para>
    /// </summary>
    internal sealed class DiagnosticLogEntry : INotifyPropertyChanged
    {
        private DateTime _lastSeen;
        private int _repeats;

        public DiagnosticLogEntry(DateTime seen, DiagnosticLevel level, string source, string message, string detail)
        {
            FirstSeen = seen;
            _lastSeen = seen;
            _repeats = 1;
            Level = level;
            Source = source ?? "";
            Message = message ?? "";
            Detail = detail ?? "";
        }

        public DateTime FirstSeen { get; }
        public DiagnosticLevel Level { get; }
        public string Source { get; }
        public string Message { get; }

        /// <summary>The exception chain and stack, or empty. Shown in the detail pane rather than the grid row.</summary>
        public string Detail { get; }

        public DateTime LastSeen => _lastSeen;
        public int Repeats => _repeats;

        /// <summary>Grid text: the time, plus the end of the run once there is one.</summary>
        public string TimeText => _repeats > 1
            ? $"{FirstSeen:HH:mm:ss}-{_lastSeen:HH:mm:ss}"
            : FirstSeen.ToString("HH:mm:ss", CultureInfo.InvariantCulture);

        public string CountText => _repeats > 1 ? "x" + _repeats.ToString(CultureInfo.InvariantCulture) : "";

        public string LevelText => Level switch
        {
            DiagnosticLevel.Error => "ERROR",
            DiagnosticLevel.Warning => "WARN",
            _ => "INFO"
        };

        public bool HasDetail => Detail.Length > 0;

        /// <summary>Records another occurrence of the same line. Called under the buffer's lock.</summary>
        internal void Repeat(DateTime seen)
        {
            _lastSeen = seen;
            _repeats++;
            Raise(nameof(LastSeen));
            Raise(nameof(Repeats));
            Raise(nameof(TimeText));
            Raise(nameof(CountText));
        }

        /// <summary>One line for the clipboard and the file sink. Detail is indented under it when present.</summary>
        public string ToText()
        {
            var sb = new StringBuilder();
            sb.Append(FirstSeen.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
            if (_repeats > 1)
                sb.Append(" (to ").Append(_lastSeen.ToString("HH:mm:ss", CultureInfo.InvariantCulture)).Append(", x").Append(_repeats.ToString(CultureInfo.InvariantCulture)).Append(')');
            sb.Append("  ").Append(LevelText.PadRight(5));
            sb.Append("  [").Append(Source).Append("]  ").Append(Message);

            if (Detail.Length > 0)
            {
                foreach (string line in Detail.Replace("\r\n", "\n").Split('\n'))
                    sb.AppendLine().Append("        ").Append(line);
            }

            return sb.ToString();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void Raise(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
