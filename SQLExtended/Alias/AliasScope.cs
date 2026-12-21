using Microsoft.SqlServer.TransactSql.ScriptDom;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SQLExtended.Alias;

/// <summary>A token span in the original SQL text.</summary>
public sealed class AliasOccurrence
{
    public int Start { get; set; }
    public int Length { get; set; }
}
