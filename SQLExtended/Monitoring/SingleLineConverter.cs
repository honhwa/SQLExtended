using System;
using System.Globalization;
using System.Windows.Data;

namespace SQLExtended.Monitoring
{

    /// <summary>
    /// Collapses a query's whitespace onto one line for grid display. Multi-line T-SQL in a fixed-height row shows
    /// only its first line otherwise, which is usually the least informative part ("SELECT" or a comment banner).
    /// </summary>
    internal sealed class SingleLineConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string text = value?.ToString();
            if (string.IsNullOrWhiteSpace(text)) return "—";

            var builder = new System.Text.StringBuilder(text.Length);
            bool lastWasSpace = false;
            foreach (char c in text)
            {
                bool isSpace = char.IsWhiteSpace(c);
                if (isSpace && lastWasSpace) continue;
                builder.Append(isSpace ? ' ' : c);
                lastWasSpace = isSpace;
            }

            return builder.ToString().Trim();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }
}
