using System;
using System.ComponentModel;
using System.Linq;

namespace SQLExtended.Qualify
{

    /// <summary>One row of the column picker: a column the <c>*</c> covers and whether it is ticked.</summary>
    internal sealed class ColumnPickerItem(StarColumn column, string group) : INotifyPropertyChanged
    {
        private bool _isChecked;

        public StarColumn Column { get; } = column;

        /// <summary>The heading the row sits under: <c>dbo.Person (p)</c>.</summary>
        public string Group { get; } = group;

        public string Name => Column.Column;

        private int _tickOrder;

        /// <summary>When it was ticked, counting from 1; 0 while it is not ticked. This is the insertion order.</summary>
        public int TickOrder
        {
            get => _tickOrder;
            internal set
            {
                if (_tickOrder == value)
                    return;
                _tickOrder = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TickOrder)));
            }
        }

        public bool IsChecked
        {
            get => _isChecked;
            set
            {
                if (_isChecked == value)
                    return;
                _isChecked = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsChecked)));
                Ticked?.Invoke(this);
            }
        }

        /// <summary>Raised on every tick and untick, however it was made (the checkbox itself, Space, Ctrl+A), so the model
        /// numbers them in one place.</summary>
        internal event Action<ColumnPickerItem> Ticked;

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
