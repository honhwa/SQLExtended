namespace SQLExtended.Validation.Models
{

    /// <summary>How severe a validation finding is.</summary>
    internal enum IssueSeverity
    {
        /// <summary>The reference is broken — the target does not exist / is not registered.</summary>
        Error,

        /// <summary>The reference resolves (or cannot be verified remotely). Listed for information only.</summary>
        Info
    }
}
