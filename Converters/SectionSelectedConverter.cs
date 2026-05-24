using System.Globalization;
using System.Windows.Data;
using ResSwitch.ViewModels;

namespace ResSwitch.Converters;

public sealed class SectionSelectedConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value?.ToString() == parameter?.ToString();
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is true && Enum.TryParse<SettingsSection>(parameter?.ToString(), out var section))
        {
            return section;
        }

        return System.Windows.Data.Binding.DoNothing;
    }
}
