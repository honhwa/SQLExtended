using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace SQLExtended.EnvTabs
{

    /// <summary>
    /// A rule as the grid edits it. The grid binds to this rather than to <see cref="EnvTabRule"/> directly so
    /// the colour swatch and name can be projected off the index, and so Cancel really cancels — nothing here
    /// touches the saved settings until Save copies it back.
    /// </summary>
    public sealed class EnvTabRuleRow : INotifyPropertyChanged
    {
        private bool _enabled = true;
        private string _label = "";
        private string _serverPattern = "";
        private string _databasePattern = "";
        private EnvTabMatchMode _matchMode = EnvTabMatchMode.Wildcard;
        private int _colorIndex = EnvTabPalette.NoColor;

        public EnvTabRuleRow() { }

        public EnvTabRuleRow(EnvTabRule rule)
        {
            _enabled = rule.Enabled;
            _label = rule.Label ?? "";
            _serverPattern = rule.ServerPattern ?? "";
            _databasePattern = rule.DatabasePattern ?? "";
            _matchMode = rule.MatchMode;
            _colorIndex = EnvTabPalette.Sanitize(rule.ColorIndex);
            AutoCreated = rule.AutoCreated;
        }

        public bool Enabled { get => _enabled; set => Set(ref _enabled, value); }
        public string Label { get => _label; set => Set(ref _label, value); }
        public string ServerPattern { get => _serverPattern; set => Set(ref _serverPattern, value); }
        public string DatabasePattern { get => _databasePattern; set => Set(ref _databasePattern, value); }
        public EnvTabMatchMode MatchMode { get => _matchMode; set => Set(ref _matchMode, value); }
        public bool AutoCreated { get; set; }

        public int ColorIndex
        {
            get => _colorIndex;
            set
            {
                if (!Set(ref _colorIndex, value)) return;
                OnPropertyChanged(nameof(ColorHex));
                OnPropertyChanged(nameof(ColorName));
            }
        }

        /// <summary>Swatch fill. Null for "no colour", which leaves the border empty rather than black.</summary>
        public string ColorHex => EnvTabPalette.HexOf(_colorIndex) ?? "Transparent";

        public string ColorName => EnvTabPalette.NameOf(_colorIndex);

        /// <summary>One entry in the grid's colour dropdown.</summary>
        public sealed class ColorChoice
        {
            public int Index { get; set; }
            public string Name { get; set; }
            public string Hex { get; set; }
        }

        /// <summary>"None" and then the shell's 16 colours, in palette order.</summary>
        public static IReadOnlyList<ColorChoice> ColorChoices { get; } =
            new[] { new ColorChoice { Index = EnvTabPalette.NoColor, Name = EnvTabPalette.NameOf(EnvTabPalette.NoColor), Hex = "Transparent" } }
                .Concat(EnvTabPalette.All().Select(c => new ColorChoice { Index = c.Index, Name = c.Name, Hex = c.Hex }))
                .ToList();

        public EnvTabRule ToRule() => new()
        {
            Enabled = Enabled,
            Label = Label?.Trim() ?? "",
            ServerPattern = ServerPattern?.Trim() ?? "",
            DatabasePattern = DatabasePattern?.Trim() ?? "",
            MatchMode = MatchMode,
            ColorIndex = EnvTabPalette.Sanitize(ColorIndex),
            AutoCreated = AutoCreated,
        };

        public event PropertyChangedEventHandler PropertyChanged;

        private bool Set<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        private void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
