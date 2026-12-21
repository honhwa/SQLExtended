using System;
using System.Collections.Generic;

namespace SQLExtended.Cache.Models;

/// <summary>One row of the local <c>sys.servers</c> with <c>is_linked = 1</c>.</summary>
internal sealed class LinkedServerInfo
{
    public string Name { get; set; }
    public string Product { get; set; }
    public string Provider { get; set; }
    public string DataSource { get; set; }
    public bool IsDataAccessEnabled { get; set; }
    public bool IsRpcOutEnabled { get; set; }

    /// <summary>"SQL Server", or the provider's product name, for the completion item's suffix.</summary>
    public string Description => string.IsNullOrWhiteSpace(Product) ? Provider ?? "" : Product;
}

/// <summary>A table or view on a linked server, as <c>sp_tables_ex</c> reports it.</summary>
internal sealed class LinkedObject
{
    public string Schema { get; set; }
    public string Name { get; set; }

    /// <summary>TABLE, VIEW or SYNONYM — the provider's own word, not a sys.objects type code.</summary>
    public string Type { get; set; }
}
