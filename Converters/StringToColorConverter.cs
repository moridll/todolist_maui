using System.Globalization;
using Microsoft.Maui.Controls;
using todolist.Models;

namespace todolist.Converters
{
    public class StringToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string name)
            {
                var option = TaskPalette.ByName(name);
                if (option != null && !string.IsNullOrEmpty(option.Hex))
                {
                    try
                    {
                        return Color.Parse(option.Hex);
                    }
                    catch
                    {
                        return Colors.Gray;
                    }
                }
            }
            return Colors.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
