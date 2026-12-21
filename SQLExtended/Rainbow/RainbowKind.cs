namespace SQLExtended.Rainbow
{

    /// <summary>What a <see cref="RainbowPair"/> was found on. Purely descriptive — both colour from the same palette.</summary>
    public enum RainbowKind
    {
        Parenthesis,

        /// <summary>A block keyword: BEGIN/END, CASE/END, and the END TRY / END CATCH forms.</summary>
        Block
    }
}
