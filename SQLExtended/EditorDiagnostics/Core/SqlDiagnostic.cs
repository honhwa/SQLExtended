namespace SQLExtended.EditorDiagnostics;

/// <summary>
/// One editor diagnostic: a syntax error or a lint finding. <see cref="Line"/> and <see cref="Column"/>
/// are 1-based, as ScriptDom reports them. <see cref="Length"/> is 0 when the source (a parse error) carries
/// no extent; <see cref="DiagnosticSpanMapper"/> then underlines up to 30 characters of the line.
/// </summary>
public sealed class SqlDiagnostic
{
    public string RuleId { get; }
    public string Message { get; }
    public int Line { get; }
    public int Column { get; }
    public int Length { get; }

    public SqlDiagnostic(string ruleId, string message, int line, int column, int length)
    {
        RuleId = ruleId;
        Message = message ?? string.Empty;
        Line = line;
        Column = column;
        Length = length;
    }
}
