
using WeatherStationApp.Services;
using WeatherStationApp.Models;
using Microsoft.Maui.Controls.Shapes;

namespace WeatherStationApp;

public partial class MainPage : ContentPage
{
    private readonly WeatherService _weatherService;
    private readonly StorageService _storageService;

    private AppSettings _settings = new();

    public MainPage()
    {
        InitializeComponent();

        _weatherService = new WeatherService();
        _storageService = new StorageService();
    }
    protected override void OnAppearing()
    {
    base.OnAppearing();

    LoadDashboardAsync();
    }

    private async void LoadDashboardAsync()
    {
        AppSettings? savedSettings =
            await _storageService.LoadAsync<AppSettings>("settings.json");

        if (savedSettings != null)
            _settings = savedSettings;

        City? selectedCity = null;

List<City>? savedCities =
    await _storageService.LoadAsync<List<City>>("locations.json");

if (savedCities != null)
{
    selectedCity = savedCities.FirstOrDefault(
        city => city.DisplayName == _settings.DefaultLocation);
}

if (selectedCity == null && savedCities != null)
{
    selectedCity = savedCities.FirstOrDefault(
        city => city.IsFavourite);
}

double latitude = 53.2707;
double longitude = -9.0568;

if (selectedCity != null)
{
    LocationLabel.Text = selectedCity.DisplayName;

    latitude = selectedCity.Latitude;
    longitude = selectedCity.Longitude;
}

    await LoadWeather(latitude, longitude);
    await LoadForecast(latitude, longitude);
    await LoadHourlyForecast(latitude, longitude);
}

    private double ConvertTemperature(double celsius)
    {
        if (_settings.TemperatureUnit == "Fahrenheit")
            return (celsius * 9 / 5) + 32;

        return celsius;
    }

    private string TemperatureText(double celsius)
    {
        string symbol = _settings.TemperatureUnit == "Fahrenheit" ? "°F" : "°C";

        return $"{ConvertTemperature(celsius):0}{symbol}";
    }

    private double ConvertWindSpeed(double kmh)
    {
        if (_settings.WindSpeedUnit == "mph")
            return kmh * 0.621371;

        return kmh;
    }

    private string WindSpeedText(double kmh)
    {
        return $"{ConvertWindSpeed(kmh):0} {_settings.WindSpeedUnit}";
    }

    
private async Task LoadWeather(double latitude = 53.2707, double longitude = -9.0568)
{
    var weather = await _weatherService.GetWeatherAsync(latitude, longitude);

    if (weather == null)
    {
        await DisplayAlertAsync(
            "Weather unavailable",
            "Unable to retrieve weather data. Please check your internet connection.",
            "OK");

        return;
    }

    TemperatureLabel.Text = TemperatureText(weather.Temperature);
    WeatherDescriptionLabel.Text = weather.GetWeatherDescription();

    FeelsLikeLabel.Text = $"Feels like {TemperatureText(weather.FeelsLike)}";
    WindLabel.Text = WindSpeedText(weather.WindSpeed);
    HumidityLabel.Text = $"{weather.Humidity:0}%";
}
    private async Task LoadForecast(double latitude, double longitude)
    {
        var forecasts = await _weatherService.GetForecastAsync();

        if (forecasts == null)
        {
            await DisplayAlertAsync(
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
                Text = $"{TemperatureText(day.MaxTemperature)} / {TemperatureText(day.MinTemperature)}",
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
    private async Task LoadHourlyForecast(double latitude, double longitude)    {
        var forecasts = await _weatherService.GetHourlyForecastAsync();

        if (forecasts == null || forecasts.Count == 0)
            return;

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
                        Text = TemperatureText(hour.Temperature),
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
