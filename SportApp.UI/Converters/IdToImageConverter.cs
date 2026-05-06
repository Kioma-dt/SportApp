using System.Globalization;

namespace SportApp.UI.Converters
{
    public class IdToImageConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {

            var dir = ImageFilePathService.GetImagesDirectory();

            var file = Directory
                .GetFiles(dir, $"{(Guid)value}.*")
                .FirstOrDefault();

            if (file != null)
            {
                return ImageSource.FromFile(file);
            }

            return ImageSource.FromFile("placeholder.jpg");
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
