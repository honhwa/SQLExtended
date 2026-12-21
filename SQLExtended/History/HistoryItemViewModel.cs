using SQLExtended.History.Models;
using System;
using System.Linq;

namespace SQLExtended.History
{

    /// <summary>Row VM for the history list. Holds enough to render without re-querying.</summary>
    public sealed class HistoryItemViewModel
    {
        public HistoryItemViewModel(HistorySnapshot snap)
        {
            Id = snap.Id;
            DocumentTitle = snap.DocumentTitle;
            var local = snap.CapturedAtUtc.ToLocalTime();
            TimeDisplay = local.ToString(IsToday(local) ? "HH:mm:ss" : "MMM d HH:mm");
            FullTimeDisplay = local.ToString("yyyy-MM-dd HH:mm:ss");
            LengthDisplay = FormatLength(snap.TextLength);
            PreviewLine = snap.Preview;
        }

        public long Id { get; }
        public string DocumentTitle { get; }
        public string TimeDisplay { get; }
        public string FullTimeDisplay { get; }
        public string LengthDisplay { get; }
        public string PreviewLine { get; }

        private static bool IsToday(DateTime local) => local.Date == DateTime.Now.Date;

        private static string FormatLength(int chars)
        {
            if (chars < 1024) return $"{chars} ch";
            return $"{chars / 1024.0:0.#} KB";
        }
    }
}
