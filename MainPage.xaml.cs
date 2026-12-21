
using WeatherStationApp.Services;
using WeatherStationApp.Models;
using Microsoft.Maui.Controls.Shapes;

namespace WeatherStationApp;

public partial class MainPage : ContentPage
{
    private readonly WeatherService _weatherService;
    private readonly StorageService _storageService;

    private AppSettings _settings = new();

    private Color MainTextColor =>
        Application.Current!.RequestedTheme == AppTheme.Dark
            ? Colors.White
            : Color.FromArgb("#172554");

    private Color SecondaryTextColor =>
        Application.Current!.RequestedTheme == AppTheme.Dark
            ? Color.FromArgb("#CBD5E1")
            : Color.FromArgb("#64748B");

    private Color CardColor =>
        Application.Current!.RequestedTheme == AppTheme.Dark
            ? Color.FromArgb("#1E293B")
            : Colors.White;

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

        Application.Current!.UserAppTheme =
            _settings.Theme == "Dark" ? AppTheme.Dark : AppTheme.Light;

        List<City>? savedCities =
            await _storageService.LoadAsync<List<City>>("locations.json");

        City? selectedCity = savedCities?.FirstOrDefault(
            city => city.DisplayName == _settings.DefaultLocation);

        if (selectedCity == null)
            selectedCity = savedCities?.FirstOrDefault(city => city.IsFavourite);

        double latitude = selectedCity?.Latitude ?? 53.2707;
        double longitude = selectedCity?.Longitude ?? -9.0568;

        LocationLabel.Text = selectedCity?.DisplayName ?? "Galway, Ireland";

        await LoadWeather(latitude, longitude);
        await LoadForecast(latitude, longitude);
        await LoadHourlyForecast(latitude, longitude);
    }

    private double ConvertTemperature(double celsius)
    {
        return _settings.TemperatureUnit == "Fahrenheit"
            ? (celsius * 9 / 5) + 32
            : celsius;
    }

    private string TemperatureText(double celsius)
    {
        string symbol = _settings.TemperatureUnit == "Fahrenheit" ? "°F" : "°C";
        return $"{ConvertTemperature(celsius):0}{symbol}";
    }

    private string WindSpeedText(double kmh)
    {
        double speed = _settings.WindSpeedUnit == "mph"
            ? kmh * 0.621371
            : kmh;

        return $"{speed:0} {_settings.WindSpeedUnit}";
    }

    private async Task LoadWeather(double latitude, double longitude)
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
        CurrentWeatherIcon.Text = weather.GetWeatherIcon();
        WeatherDescriptionLabel.Text = weather.GetWeatherDescription();
        FeelsLikeLabel.Text = $"Feels like {TemperatureText(weather.FeelsLike)}";
        WindLabel.Text = WindSpeedText(weather.WindSpeed);
        HumidityLabel.Text = $"{weather.Humidity:0}%";
    }

    private async Task LoadForecast(double latitude, double longitude)
    {
        var forecasts = await _weatherService.GetForecastAsync(latitude, longitude);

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
                        Text = $"{day.GetWeatherIcon()}  {day.Date}",
                        TextColor = MainTextColor,
                        FontAttributes = FontAttributes.Bold,
                        FontSize = 15
                    },
                    new Label
                    {
                        Text = day.GetWeatherDescription(),
                        FontSize = 12,
                        TextColor = SecondaryTextColor
                    }
                }
            };

            var temperatures = new Label
            {
                Text = $"{TemperatureText(day.MaxTemperature)} / {TemperatureText(day.MinTemperature)}",
                TextColor = MainTextColor,
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Center
            };

            var rain = new Label
            {
                Text = $"{day.RainProbability}% rain",
                FontSize = 11,
                TextColor = Color.FromArgb("#60A5FA"),
                VerticalOptions = LayoutOptions.Center
            };

            row.Add(dayDetails, 0, 0);
            row.Add(temperatures, 1, 0);
            row.Add(rain, 2, 0);

            ForecastList.Children.Add(row);
        }
    }

    private async Task LoadHourlyForecast(double latitude, double longitude)
    {
        var forecasts = await _weatherService.GetHourlyForecastAsync(latitude, longitude);

        if (forecasts == null || forecasts.Count == 0)
            return;

        HourlyForecastList.Children.Clear();

        foreach (var hour in forecasts)
        {
            var card = new Border
            {
                BackgroundColor = CardColor,
                Padding = 12,
                Stroke = SecondaryTextColor,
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
                        TextColor = SecondaryTextColor
                    },
                    new Label
                    {
                        Text = hour.GetWeatherIcon(),
                        FontSize = 25,
                        HorizontalTextAlignment = TextAlignment.Center
                    },
                    new Label
                    {
                        Text = hour.GetWeatherDescription(),
                        FontSize = 10,
                        TextColor = MainTextColor,
                        HorizontalTextAlignment = TextAlignment.Center
                    },
                    new Label
                    {
                        Text = TemperatureText(hour.Temperature),
                        FontSize = 18,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = MainTextColor
                    },
                    new Label
                    {
                        Text = $"{hour.RainProbability}% rain",
                        FontSize = 10,
                        TextColor = Color.FromArgb("#60A5FA")
                    }
                }
            };

            card.Content = content;
            HourlyForecastList.Children.Add(card);
        }
    }

    private async void OnOpenMeteoTapped(object? sender, TappedEventArgs e)
    {
        await Launcher.Default.OpenAsync("https://open-meteo.com/");
    }
}
