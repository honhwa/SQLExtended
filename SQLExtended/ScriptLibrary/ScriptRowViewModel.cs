using SQLExtended.ScriptLibrary.Models;
using System;
using System.Linq;
using System.Windows;

namespace SQLExtended.ScriptLibrary
{

    /// <summary>Row VM for the script list. Exposes display-friendly members for binding.</summary>
    public sealed class ScriptRowViewModel
    {
        public ScriptRowViewModel(LibraryScript script) => Script = script;

        public LibraryScript Script { get; }
        public string Name => Script.Name;
        public string Category => string.IsNullOrWhiteSpace(Script.Category) ? "General" : Script.Category;
        public Visibility BuiltInBadgeVisibility => Script.IsBuiltIn ? Visibility.Visible : Visibility.Collapsed;
    }
}
