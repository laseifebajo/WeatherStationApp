
using WeatherStationApp.Models;
using WeatherStationApp.Services;
using Microsoft.Maui.Controls.Shapes;

namespace WeatherStationApp.Views;

public partial class ComparePage : ContentPage
{
    private readonly WeatherService _weatherService = new();
    private readonly StorageService _storageService = new();

    private const string StorageFileName = "locations.json";

    private bool IsDarkMode =>
        Application.Current?.RequestedTheme == AppTheme.Dark;

    private Color CardBackground =>
        IsDarkMode
            ? Color.FromArgb("#1E293B")
            : Colors.White;

    private Color MainTextColor =>
        IsDarkMode
            ? Colors.White
            : Color.FromArgb("#172554");

    private Color SecondaryTextColor =>
        IsDarkMode
            ? Color.FromArgb("#CBD5E1")
            : Color.FromArgb("#64748B");

    public ComparePage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadComparisonAsync();
    }

    private async void OnRefreshClicked(object? sender, EventArgs e)
    {
        await LoadComparisonAsync();
    }

    private async Task LoadComparisonAsync()
    {
        ComparisonList.Children.Clear();

        try
        {
            List<City>? cities =
                await _storageService.LoadAsync<List<City>>(
                    StorageFileName);

            if (cities == null || cities.Count == 0)
            {
                ComparisonList.Children.Add(new Label
                {
                    Text = "No saved locations available.",
                    TextColor = SecondaryTextColor
                });

                return;
            }

            foreach (City city in cities)
            {
                Label loadingLabel = new()
                {
                    Text = $"Loading weather for {city.DisplayName}...",
                    TextColor = SecondaryTextColor
                };

                ComparisonList.Children.Add(loadingLabel);

                WeatherData? weather =
                    await _weatherService.GetWeatherAsync(
                        city.Latitude,
                        city.Longitude);

                ComparisonList.Children.Remove(loadingLabel);

                if (weather == null)
                    continue;

                Border weatherCard = new()
                {
                    BackgroundColor = CardBackground,
                    Stroke = IsDarkMode
                        ? Color.FromArgb("#334155")
                        : Color.FromArgb("#E2E8F0"),
                    Padding = 18,
                    StrokeShape = new RoundRectangle
                    {
                        CornerRadius = 18
                    },
                    Content = new VerticalStackLayout
                    {
                        Spacing = 9,
                        Children =
                        {
                            new Label
                            {
                                Text = city.DisplayName,
                                FontSize = 20,
                                FontAttributes = FontAttributes.Bold,
                                TextColor = MainTextColor
                            },
                            new Label
                            {
                                Text = $"{weather.Temperature:F1}°C",
                                FontSize = 34,
                                FontAttributes = FontAttributes.Bold,
                                TextColor = Color.FromArgb("#2563EB")
                            },
                            new Label
                            {
                                Text = weather.GetWeatherDescription(),
                                FontSize = 16,
                                TextColor = SecondaryTextColor
                            },
                            new Label
                            {
                                Text = $"Feels like: {weather.FeelsLike:F1}°C",
                                TextColor = SecondaryTextColor
                            },
                            new Label
                            {
                                Text = $"Wind: {weather.WindSpeed:F1} km/h",
                                TextColor = SecondaryTextColor
                            },
                            new Label
                            {
                                Text = $"Humidity: {weather.Humidity:F0}%",
                                TextColor = SecondaryTextColor
                            }
                        }
                    }
                };

                ComparisonList.Children.Add(weatherCard);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Comparison error",
                $"Unable to load comparisons: {ex.Message}",
                "OK");
        }
    }
}
