using System;

namespace SQLExtended.Tabs;

/// <summary>A query window tracked by the tab list. Placeholder — see .claude/plans/port-quill-4-features.md.</summary>
public sealed class TabRecord
{
    public string Key { get; set; }
    public string Name { get; set; }
    public string CustomName { get; set; }
    public string Server { get; set; }
    public string Database { get; set; }
    public string File { get; set; }
    public string TextPreview { get; set; }
    public bool IsOpen { get; set; }
    public long SessionId { get; set; }
    public DateTime CreatedUtc { get; set; }
    public DateTime LastEditedUtc { get; set; }
    public DateTime LastRunUtc { get; set; }
    public DateTime? ClosedUtc { get; set; }
}
