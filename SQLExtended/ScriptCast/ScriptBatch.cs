namespace SQLExtended.ScriptCast
{

    /// <summary>One batch of a script: the text sent to the server, how many times (<c>GO 5</c>), and its first line in the script.</summary>
    internal sealed class ScriptBatch(string text, int repeatCount, int startLine)
    {
        public string Text { get; } = text;
        public int RepeatCount { get; } = repeatCount;

        /// <summary>1-based line of the script the batch starts on, so a server's line number can be mapped back.</summary>
        public int StartLine { get; } = startLine;
    }
}
