using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace OFG.Helpers
{
    [ValueConversion(typeof(Enum), typeof(Visibility))]
    public class EnumToVisibilityConverter : IValueConverter
    {
        // ConverterParameter: single name or comma-separated enum names to match.
        // Prefix parameter with '!' to invert the match (e.g. "!CheckBox").
        // Example usages in XAML:
        //   ConverterParameter="CheckBox"
        //   ConverterParameter="TextBox,ComboBox"
        //   ConverterParameter="!CheckBox"  (visible when NOT CheckBox)
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Null value -> Collapsed
            if (value == null) return Visibility.Collapsed;

            var current = value.ToString();

            var param = parameter as string;
            if (string.IsNullOrWhiteSpace(param))
            {
                // No parameter provided -> Visible if value is not the default enum string "0" or empty
                return string.IsNullOrEmpty(current) ? Visibility.Collapsed : Visibility.Visible;
            }

            var invert = false;
            param = param.Trim();
            if (param.StartsWith("!"))
            {
                invert = true;
                param = param.Substring(1).Trim();
            }

            var targets = param.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                               .Select(s => s.Trim())
                               .Where(s => !string.IsNullOrEmpty(s))
                               .ToArray();

            var isMatch = targets.Any(t => string.Equals(t, current, StringComparison.OrdinalIgnoreCase));

            var visible = invert ? !isMatch : isMatch;
            return visible ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}