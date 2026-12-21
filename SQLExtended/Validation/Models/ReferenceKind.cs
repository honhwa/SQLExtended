namespace SQLExtended.Validation.Models
{

    /// <summary>What kind of reference the finding describes.</summary>
    internal enum ReferenceKind
    {
        Local,
        CrossDatabase,
        LinkedServer
    }
}
