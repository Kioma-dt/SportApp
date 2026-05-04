using System.Globalization;

namespace SportApp.UI.Converters
{
    public class ScoreToColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if ((int)value < 7)
            {
                return Colors.LightPink;
            }

            return Colors.WhiteSmoke;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
