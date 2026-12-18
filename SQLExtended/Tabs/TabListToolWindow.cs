using Microsoft.VisualStudio.Shell;
using System;

namespace SQLExtended.Tabs;

[System.Runtime.InteropServices.Guid("E4A7B9C2-5D81-4F3E-9A64-1C2B3D4E5F60")]
public sealed class TabListToolWindow : ToolWindowPane
{
    public TabListToolWindow() : base(null)
    {
        Caption = "SQLExtended Tabs";
        Content = new TabListControl();
    }
}
