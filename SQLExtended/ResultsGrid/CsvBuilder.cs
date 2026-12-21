using System;
using System.Collections.Generic;
using System.Text;

namespace SQLExtended.ResultsGrid;

/// <summary>
/// Builds CSV text from grid cells. Free of the grid and clipboard so the test project can link it: every
/// mistake here produces a file that opens without complaint while moving data into the wrong column or
/// turning a value into a formula, which is exactly the failure no assertion on the grid would catch.
/// </summary>
public static class CsvBuilder
{
    public static string Build(IReadOnlyList<IReadOnlyList<string>> rows, CsvOptions options)
    {
        options ??= new CsvOptions();
        if (rows == null || rows.Count == 0) return string.Empty;

        var sb = new StringBuilder();
        if (options.Utf8Bom) sb.Append('\uFEFF');

        // CRLF is the interchange default Excel and SSMS both read back; using Environment.NewLine
        // keeps the tests platform-neutral while the SSMS host (Windows) produces CRLF as expected.
        string newline = Environment.NewLine;

        if (options.IncludeHeader && options.Header.Count > 0)
        {
            AppendRow(sb, options.Header, options, newline);
            sb.Append(newline);
        }

        for (int i = 0; i < rows.Count; i++)
        {
            AppendRow(sb, rows[i], options, newline);
            if (i < rows.Count - 1) sb.Append(newline);
        }
        return sb.ToString();
    }

    private static void AppendRow(StringBuilder sb, IReadOnlyList<string> cells, CsvOptions options, string newline)
    {
        for (int c = 0; c < cells.Count; c++)
        {
            if (c > 0) sb.Append(options.Delimiter);
            sb.Append(Field(cells[c], options, newline));
        }
    }

    private static string Field(string value, CsvOptions options, string newline)
    {
        if (value == null)
            return options.NullToken == null ? string.Empty : Escape(options.NullToken, options, newline);

        string text = value;
        if (options.GuardFormula && text.Length > 0 &&
            (text[0] == '=' || text[0] == '+' || text[0] == '-' || text[0] == '@'))
            text = "'" + text;

        return Escape(text, options, newline);
    }

    private static string Escape(string text, CsvOptions options, string newline)
    {
        bool needsQuote = options.QuoteAll ||
            text.IndexOf(options.Delimiter) >= 0 ||
            text.IndexOf('"') >= 0 ||
            text.IndexOf('\r') >= 0 ||
            text.IndexOf('\n') >= 0;
        if (!needsQuote) return text;
        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }
}
