namespace SQLExtended.IntelliSense
{

    /// <summary>
    /// A single ALTER clause for completion — either an alterable object kind (the word(s)
    /// that follow ALTER) or a sub-action of ALTER TABLE — with a one-line description.
    /// </summary>
    internal sealed class AlterClause
    {
        public AlterClause(string keyword, string description)
        {
            Keyword = keyword;
            Description = description;
        }

        public string Keyword { get; }
        public string Description { get; }
    }
}
