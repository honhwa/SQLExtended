using System;
using System.Linq;

namespace SQLExtended.Settings
{

    /// <summary>
    /// One entry in the comment colour-scheme combo. A wrapper rather than binding the enum directly so the
    /// list shows the scheme's display name — the combo has no DisplayMemberPath, and an enum would show as
    /// "MonochromeRamp".
    /// </summary>
    /// <summary>One row of the Keyboard Shortcuts tab.</summary>
    internal sealed class ShortcutItem(string command, string shortcut)
    {
        public string Command { get; } = command;
        public string Shortcut { get; } = shortcut;
    }
}
