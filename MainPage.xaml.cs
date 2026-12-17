
using WeatherStationApp.Services;
using WeatherStationApp.Models;
using Microsoft.Maui.Controls.Shapes;

namespace WeatherStationApp;

public partial class MainPage : ContentPage
{
    private readonly WeatherService _weatherService;

    public MainPage()
    {
        InitializeComponent();

        _weatherService = new WeatherService();

        LoadWeather();
		LoadForecast();
		LoadHourlyForecast();
    }

    private async void LoadWeather()
    {
        var weather = await _weatherService.GetWeatherAsync();

        if (weather == null)
        {
            await DisplayAlert(
                "Weather unavailable",
                "Unable to retrieve weather data. Please check your internet connection.",
                "OK");

            return;
        }

        TemperatureLabel.Text = $"{weather.Temperature:0}°";
		WeatherDescriptionLabel.Text = weather.GetWeatherDescription();
        FeelsLikeLabel.Text = $"Feels like {weather.FeelsLike:0}°";
        WindLabel.Text = $"{weather.WindSpeed:0} km/h";
        HumidityLabel.Text = $"{weather.Humidity:0}%";
    }

private async void LoadForecast()
{
    var forecasts = await _weatherService.GetForecastAsync();

    if (forecasts == null)
    {
        await DisplayAlert(
            "Forecast unavailable",
            "Unable to retrieve the five-day forecast.",
            "OK");

        return;
    }

    ForecastList.Children.Clear();

    foreach (var day in forecasts)
    {
        var row = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Auto)
            },
            ColumnSpacing = 12
        };

        var dayDetails = new VerticalStackLayout
        {
            Spacing = 3,
            Children =
            {
                new Label
                {
                    Text = day.Date,
                    TextColor = Color.FromArgb("#172554"),
                    FontAttributes = FontAttributes.Bold
                },
                new Label
                {
                    Text = day.GetWeatherDescription(),
                    FontSize = 12,
                    TextColor = Color.FromArgb("#64748B")
                }
            }
        };

        var temperatures = new Label
        {
            Text = $"{day.MaxTemperature:0}° / {day.MinTemperature:0}°",
            TextColor = Color.FromArgb("#172554"),
            FontAttributes = FontAttributes.Bold,
            VerticalOptions = LayoutOptions.Center
        };

        var rain = new Label
        {
            Text = $"{day.RainProbability}% rain",
            FontSize = 11,
            TextColor = Color.FromArgb("#2563EB"),
            VerticalOptions = LayoutOptions.Center
        };

        row.Add(dayDetails, 0, 0);
        row.Add(temperatures, 1, 0);
        row.Add(rain, 2, 0);

        ForecastList.Children.Add(row);
    }
}

private async void LoadHourlyForecast()
{
    var forecasts = await _weatherService.GetHourlyForecastAsync();

    if (forecasts == null || forecasts.Count == 0)
    {
        return;
    }

    HourlyForecastList.Children.Clear();

    foreach (var hour in forecasts)
    {
        var card = new Border
        {
            BackgroundColor = Colors.White,
            Padding = 12,
            Stroke = Color.FromArgb("#D1D5DB"),
            StrokeShape = new RoundRectangle
            {
                CornerRadius = 16
            },
            WidthRequest = 85
        };

        var content = new VerticalStackLayout
        {
            Spacing = 10,
            HorizontalOptions = LayoutOptions.Center,
            Children =
            {
                new Label
                {
                    Text = hour.Time,
                    FontSize = 11,
                    TextColor = Color.FromArgb("#64748B")
                },
                new Label
                {
                    Text = hour.GetWeatherDescription(),
                    FontSize = 10,
                    TextColor = Color.FromArgb("#172554"),
                    HorizontalTextAlignment = TextAlignment.Center
                },
                new Label
                {
                    Text = $"{hour.Temperature:0}°",
                    FontSize = 18,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Color.FromArgb("#172554")
                },
                new Label
                {
                    Text = $"{hour.RainProbability}% rain",
                    FontSize = 10,
                    TextColor = Color.FromArgb("#2563EB")
                }
            }
        };

        card.Content = content;

        HourlyForecastList.Children.Add(card);
    }
}


}
