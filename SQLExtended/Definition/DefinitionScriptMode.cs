using System;

namespace SQLExtended.Definition
{

    /// <summary>Which statement Open Definition scripts a module (procedure, view, function, trigger) as.</summary>
    public enum DefinitionScriptMode
    {
        /// <summary>The definition exactly as stored — <c>CREATE</c>, which fails against the object it came from.</summary>
        Create,
        Alter,
        /// <summary>Runs whether or not the object exists. SQL Server 2016 SP1 and later.</summary>
        CreateOrAlter
    }
}
