using ExcursionsApp.Helpers;
using ExcursionsApp.Models;
using Microsoft.Web.WebView2.Core;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace ExcursionsApp
{
    public partial class MapWindow : Window
    {
        public MapWindow(List<Excursion> excursions)
        {
            InitializeComponent();

            // Инициализация WebView2
            WebView.CoreWebView2InitializationCompleted += WebView_CoreWebView2InitializationCompleted;

            // Запуск инициализации
            WebView.EnsureCoreWebView2Async(null);
        }

        private async void WebView_CoreWebView2InitializationCompleted(object sender, CoreWebView2InitializationCompletedEventArgs e)
        {
            if (e.IsSuccess)
            {
                // Генерация маркеров
                var markers = new StringBuilder();
                foreach (var exc in DatabaseHelper.GetExcursions())
                {
                    if (exc.Latitude.HasValue && exc.Longitude.HasValue)
                    {
                        string title = exc.Title.Replace("'", "\\'");
                        markers.AppendLine(
                            $"new ymaps.Placemark([{exc.Latitude:F6}, {exc.Longitude:F6}], {{" +
                            $"balloonContent: '<b>{title}</b><br>Цена: {exc.Price}₽<br>Часы: {exc.DurationHours}'" +
                            $"}}, {{ preset: 'islands#greenDotIcon' }}),");
                    }
                }

                string html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Экскурсии</title>
    <script src='https://api.maps.yandex.ru/2.1/?lang=ru_RU' type='text/javascript'></script>
    <style>
        html, body, #map {{ width: 100%; height: 100%; margin: 0; padding: 0; }}
    </style>
</head>
<body>
    <div id='map'></div>
    <script>
        ymaps.ready(function () {{
            var map = new ymaps.Map('map', {{
                center: [55.76, 37.64],
                zoom: 10
            }});

            var markers = [
                {markers}
            ];

            markers.forEach(m => map.geoObjects.add(m));

            if (markers.length > 0) {{
                map.setBounds(map.geoObjects.getBounds(), {{ checkZoomRange: true }});
            }}
        }});
    </script>
</body>
</html>";

                // Загружаем HTML
                WebView.NavigateToString(html);
            }
            else
            {
                MessageBox.Show("Ошибка инициализации WebView2");
            }
        }
    }
}