using System;
using System.ComponentModel;
using System.Linq;

namespace SQLExtended.Settings
{

    /// <summary>
    /// Row model for the placeholder defaults DataGrid.
    /// </summary>
    internal sealed class PlaceholderDefaultItem : INotifyPropertyChanged
    {
        private string _defaultValue;

        public string Name { get; set; }

        public string DefaultValue
        {
            get => _defaultValue;
            set
            {
                if (_defaultValue != value)
                {
                    _defaultValue = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DefaultValue)));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
