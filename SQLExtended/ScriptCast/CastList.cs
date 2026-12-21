using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SQLExtended.ScriptCast;

/// <summary>
/// A named target list, stored as a hand-editable JSON file (issue #13's format). Never holds credentials: the
/// writer has nowhere to put them, and the reader ignores any it finds and says so.
/// </summary>
internal sealed class CastList
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public List<CastListServer> Servers { get; } = new();

    /// <summary>What the reader skipped or merged. The rest of the list still loads; these are shown, not thrown.</summary>
    public List<string> Issues { get; } = new();

    public int DatabaseCount => Servers.Sum(s => s.Databases.Count);
}
