namespace SQLExtended.Comments;

/// <summary>
/// One coloured run in a script: where it starts, how long it is, and which role it plays. A plain comment
/// produces no mark at all and keeps SSMS's own comment colour.
/// </summary>
/// <param name="start">Character offset into the script the run starts at.</param>
/// <param name="length">
/// Length of the run with trailing whitespace removed. A single-line comment's token runs to the end of the
/// line, and colouring that newline stretches the tag across the rest of the line on screen.
/// </param>
/// <param name="kind">The role.</param>
public readonly struct CommentMark(int start, int length, CommentMarkKind kind)
{
    public int Start { get; } = start;

    public int Length { get; } = length;

    public CommentMarkKind Kind { get; } = kind;

    public int End => Start + Length;

    public override string ToString() => $"{Kind}@{Start}+{Length}";
}
