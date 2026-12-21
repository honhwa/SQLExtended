using System;
using System.Collections.Generic;
using System.Globalization;

namespace SQLExtended.ResultsGrid.Aggregates
{

    /// <summary>
    /// Accumulates one column's selected cells. Fed one cell at a time so a column's row and the "all
    /// selected" row can be built in a single pass over the grid rather than by buffering every value twice.
    ///
    /// <para><b>Everything here parses rendered text, because that is all the grid has.</b>
    /// <c>IGridStorage.GetCellDataAsString</c> is the only value accessor SSMS exposes — there is no typed
    /// path to the underlying data — so a "numeric" column is one whose displayed values all parse as
    /// numbers, not one whose SQL type is numeric. Two consequences worth knowing before trusting a figure:
    /// a <c>varchar</c> column holding digits will be summed, and <c>DistinctCount</c> counts distinct
    /// *renderings*, so two <c>datetime2(7)</c> values that differ below the displayed precision count once.</para>
    ///
    /// <para><b>Sums are computed in <see cref="decimal"/> wherever they fit.</b> The columns people select
    /// and total are money and decimal columns, and accumulating those in <see cref="double"/> loses cents
    /// silently — the failure mode being a total that is nearly right. Floating point is used only when a
    /// value cannot be a decimal at all (a <c>float</c> rendered as <c>1E+300</c>) or the running total
    /// overflows, and the result then carries <see cref="GridColumnAggregate.Approximate"/> so the display
    /// can say so.</para>
    /// </summary>
    internal sealed class GridAggregateAccumulator
    {
        private long _cells, _nulls, _blanks, _totalChars, _maxChars;

        /// <summary>Non-NULL, non-blank cells — the population type inference has to explain.</summary>
        private long _values;
        private long _numericValues, _dateValues;

        private readonly HashSet<string> _distinct = new(StringComparer.Ordinal);

        private decimal _sumDec;
        private double _sumDbl;
        private bool _decimalUsable = true;
        private int _scale;

        private double _minNum, _maxNum;
        private string _minNumText, _maxNumText;
        private DateTime _minDate, _maxDate;
        private string _minDateText, _maxDateText;
        private string _minText, _maxText;

        /// <summary>Adds one selected cell. <paramref name="value"/> is null for a SQL NULL, which is what
        /// separates it from an empty string — a distinction the grid's own "NULL" rendering throws away.</summary>
        public void Add(string value)
        {
            _cells++;

            if (value == null)
            {
                _nulls++;
                return;
            }

            _distinct.Add(value);
            _totalChars += value.Length;
            if (value.Length > _maxChars)
                _maxChars = value.Length;

            if (value.Length == 0 || string.IsNullOrWhiteSpace(value))
            {
                _blanks++;
                return;
            }

            _values++;

            if (_minText == null || string.CompareOrdinal(value, _minText) < 0)
                _minText = value;
            if (_maxText == null || string.CompareOrdinal(value, _maxText) > 0)
                _maxText = value;

            if (TryParseNumber(value, out double dbl, out decimal? dec, out int scale))
            {
                _numericValues++;
                if (scale > _scale)
                    _scale = scale;

                _sumDbl += dbl;
                if (_decimalUsable)
                {
                    if (dec.HasValue)
                    {
                        try { _sumDec += dec.Value; }
                        catch (OverflowException) { _decimalUsable = false; }
                    }
                    else
                    {
                        _decimalUsable = false;
                    }
                }

                if (_minNumText == null || dbl < _minNum) { _minNum = dbl; _minNumText = value; }
                if (_maxNumText == null || dbl > _maxNum) { _maxNum = dbl; _maxNumText = value; }
            }
            else if (TryParseDate(value, out DateTime dt))
            {
                _dateValues++;
                if (_minDateText == null || dt < _minDate) { _minDate = dt; _minDateText = value; }
                if (_maxDateText == null || dt > _maxDate) { _maxDate = dt; _maxDateText = value; }
            }
        }

        public GridColumnAggregate Build(string columnName, int ordinal)
        {
            var result = new GridColumnAggregate
            {
                ColumnName = columnName,
                Ordinal = ordinal,
                Cells = _cells,
                Nulls = _nulls,
                NonNull = _cells - _nulls,
                Blanks = _blanks,
                DistinctCount = _distinct.Count,
                TotalChars = _totalChars,
                MaxChars = _maxChars
            };

            // A column counts as numeric (or as dates) only when *every* value it holds is one. A single
            // stray value is the difference between a total that means something and one that quietly
            // ignored rows.
            if (_values == 0)
                result.Kind = GridValueKind.Empty;
            else if (_numericValues == _values)
                result.Kind = GridValueKind.Numeric;
            else if (_dateValues == _values)
                result.Kind = GridValueKind.DateTime;
            else
                result.Kind = GridValueKind.Text;

            switch (result.Kind)
            {
                case GridValueKind.Numeric:
                    result.Scale = _scale;
                    result.MinText = _minNumText;
                    result.MaxText = _maxNumText;
                    if (_decimalUsable)
                    {
                        result.SumDecimal = _sumDec;
                        result.AverageDecimal = _sumDec / _values;
                    }
                    else
                    {
                        result.SumDouble = _sumDbl;
                        result.AverageDouble = _sumDbl / _values;
                    }
                    break;

                case GridValueKind.DateTime:
                    result.MinText = _minDateText;
                    result.MaxText = _maxDateText;
                    break;

                case GridValueKind.Text:
                    result.MinText = _minText;
                    result.MaxText = _maxText;
                    break;
            }

            return result;
        }

        /// <summary>
        /// Parses a rendered number. <paramref name="dec"/> is set only when the value is exactly
        /// representable as a <see cref="decimal"/>, which is what lets the caller keep an exact running total.
        ///
        /// <para><see cref="NumberStyles.AllowThousands"/> is deliberately <b>not</b> used. The grid renders
        /// numerics unseparated (<c>1234.5600</c>), so it buys nothing — and it actively breaks non-English
        /// locales, where .NET reads the invariant parse of <c>"1,5"</c> as a group separator and returns
        /// <b>15</b>. Current culture is tried first for the same reason: the grid renders with it.</para>
        /// </summary>
        internal static bool TryParseNumber(string text, out double dbl, out decimal? dec, out int scale)
        {
            dec = null;
            scale = 0;

            const NumberStyles Styles = NumberStyles.Float;
            CultureInfo culture = CultureInfo.CurrentCulture;

            if (!double.TryParse(text, Styles, culture, out dbl))
            {
                culture = CultureInfo.InvariantCulture;
                if (!double.TryParse(text, Styles, culture, out dbl))
                    return false;
            }

            if (decimal.TryParse(text, Styles, culture, out decimal parsed))
                dec = parsed;

            scale = DecimalPlaces(text, culture);
            return true;
        }

        /// <summary>Digits after the decimal separator, so a summed money column still formats to cents.
        /// Scientific notation reports 0 — the exponent makes a digit count meaningless.</summary>
        private static int DecimalPlaces(string text, CultureInfo culture)
        {
            if (text.IndexOf('e') >= 0 || text.IndexOf('E') >= 0)
                return 0;

            string separator = culture.NumberFormat.NumberDecimalSeparator;
            int at = text.LastIndexOf(separator, StringComparison.Ordinal);
            if (at < 0)
                return 0;

            int places = 0;
            for (int i = at + separator.Length; i < text.Length; i++)
            {
                if (!char.IsDigit(text[i]))
                    return places;
                places++;
            }
            return places;
        }

        /// <summary>
        /// Parses a rendered date, but only for text already shaped like one.
        ///
        /// <para><see cref="DateTime.TryParse(string, IFormatProvider, DateTimeStyles, out DateTime)"/> alone is
        /// far too willing: under an English culture it accepts <c>"1,5"</c> (a German-rendered decimal) as a
        /// date, so a text column would be labelled Date/time and its Min/Max ordered chronologically. Every
        /// shape SQL Server renders a date, time, datetime2 or datetimeoffset in carries a <c>-</c> or a
        /// <c>:</c>, so requiring one costs nothing real and removes the whole class of false positives.</para>
        /// </summary>
        private static bool TryParseDate(string text, out DateTime value)
        {
            value = default;
            if (text.Length < 6 || text.IndexOfAny(DateSeparators) < 0)
                return false;

            return DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out value) ||
                   DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out value);
        }

        private static readonly char[] DateSeparators = { '-', ':', '/' };
    }
}
