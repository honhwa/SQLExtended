using System;
using System.Globalization;

namespace SQLExtended.ResultsGrid.Aggregates
{

    /// <summary>
    /// Renders aggregates for display. Kept apart from the accumulator (and free of WPF) so the arithmetic
    /// and its presentation can be tested separately — a total that is right but shown to the wrong number
    /// of decimal places is still a wrong answer to the person reading it.
    /// </summary>
    internal static class GridAggregateFormat
    {
        /// <summary>Beyond this, grouped fixed-point notation is unreadable and loses the magnitude; below
        /// its reciprocal, fixed-point rounds a small number to a row of zeros.</summary>
        private const double FixedPointCeiling = 1e15;
        private const double FixedPointFloor = 1e-4;

        public static string Count(long value) => value.ToString("N0", CultureInfo.CurrentCulture);

        public static string Kind(GridValueKind kind) => kind switch
        {
            GridValueKind.Numeric => "Number",
            GridValueKind.DateTime => "Date/time",
            GridValueKind.Text => "Text",
            _ => "—"
        };

        /// <summary>
        /// The sum, at the same number of decimal places as the widest value that went into it — so totalling
        /// a money column yields cents rather than a rounded-looking whole number.
        /// </summary>
        public static string Sum(GridColumnAggregate column)
        {
            if (column == null)
                return null;
            if (column.SumDecimal.HasValue)
                return Fixed(column.SumDecimal.Value, column.Scale);
            return column.SumDouble.HasValue ? Approximate(column.SumDouble.Value, column.Scale) : null;
        }

        /// <summary>The mean, never below two decimal places — an average of integers that reads "3" when it
        /// is 3.33 is the one rounding nobody expects.</summary>
        public static string Average(GridColumnAggregate column)
        {
            if (column == null)
                return null;
            int places = Math.Min(6, Math.Max(2, column.Scale));
            if (column.AverageDecimal.HasValue)
                return Fixed(column.AverageDecimal.Value, places);
            return column.AverageDouble.HasValue ? Approximate(column.AverageDouble.Value, places) : null;
        }

        private static string Fixed(decimal value, int places) =>
            value.ToString("N" + Math.Min(10, Math.Max(0, places)), CultureInfo.CurrentCulture);

        private static string Approximate(double value, int places)
        {
            double magnitude = Math.Abs(value);
            if (magnitude >= FixedPointCeiling || magnitude > 0d && magnitude < FixedPointFloor)
                return value.ToString("G6", CultureInfo.CurrentCulture);
            return value.ToString("N" + Math.Min(10, Math.Max(0, places)), CultureInfo.CurrentCulture);
        }
    }
}
