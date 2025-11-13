using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OFG.ViewModels
{
    public enum AttributeControlType
    {
        TextBox,
        ComboBox,
        CheckBox
    }

    public class AttributeViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string Name { get; }

        private string _value;
        public string Value
        {
            get => _value;
            set
            {
                if (_value == value) return;
                _value = value;
                if (ControlType == AttributeControlType.CheckBox)
                {
                    _isChecked = _value.ToLowerInvariant() == "true";
                    OnPropertyChanged(nameof(IsChecked));
                }

                OnPropertyChanged();
            }
        }

        public AttributeControlType ControlType { get; set; } = AttributeControlType.TextBox;

        public ObservableCollection<string> Options { get; } = new ObservableCollection<string>();

        private bool _isChecked;
        public bool IsChecked
        {
            get => _isChecked;
            set
            {
                if (_isChecked == value) return;
                _isChecked = value;
                _value = _isChecked.ToString().ToLowerInvariant();
                OnPropertyChanged();
                OnPropertyChanged(nameof(Value));
            }
        }

        public AttributeViewModel(string name)
        {
            Name = name;
        }
    }
}
