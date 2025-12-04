// PathToImageConverter.cs
using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace ExcursionsApp
{
    [ValueConversion(typeof(string), typeof(BitmapImage))]
    public class PathToImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (value is string path && !string.IsNullOrEmpty(path))
                {
                    // Полный путь от bin/Debug
                    string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);
                    if (File.Exists(fullPath))
                    {
                        var uri = new Uri(fullPath, UriKind.Absolute);
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = uri;
                        bitmap.CacheOption = BitmapCacheOption.OnLoad; // Загружаем сразу
                        bitmap.EndInit();
                        return bitmap;
                    }
                }
            }
            catch (Exception ex)
            {
                // Логирование ошибки
                Console.WriteLine($"Ошибка загрузки изображения '{value}': {ex.Message}");
            }

            // Возвращаем заглушку
            try
            {
                return new BitmapImage(new Uri("pack://application:,,,/Images/no_image.png", UriKind.Absolute));
            }
            catch
            {
                // Если заглушка тоже не найдена
                Console.WriteLine("Ошибка: Заглушка no_image.png не найдена в ресурсах!");
                return null; // WPF покажет пустое место
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}