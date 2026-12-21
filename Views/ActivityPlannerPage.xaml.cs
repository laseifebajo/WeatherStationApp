
using System.Collections.ObjectModel;
using WeatherStationApp.Models;
using WeatherStationApp.Services;
using Microsoft.Maui.Controls.Shapes;

namespace WeatherStationApp.Views;

public partial class ActivityPlannerPage : ContentPage
{
    private readonly StorageService _storageService = new();
    private readonly WeatherService _weatherService = new();

    private readonly ObservableCollection<City> _cities = new();
    private readonly ObservableCollection<Activity> _activities = new();

    private const string LocationsFile = "locations.json";
    private const string ActivitiesFile = "activities.json";

    private bool IsDarkMode =>
        Application.Current?.RequestedTheme == AppTheme.Dark;

    private Color CardBackground =>
        IsDarkMode ? Color.FromArgb("#1E293B") : Colors.White;

    private Color MainTextColor =>
        IsDarkMode ? Colors.White : Color.FromArgb("#172554");

    private Color SecondaryTextColor =>
        IsDarkMode ? Color.FromArgb("#CBD5E1") : Color.FromArgb("#64748B");

    public ActivityPlannerPage()
    {
        InitializeComponent();

        ActivityDatePicker.MinimumDate = DateTime.Today;
        ActivityDatePicker.Date = DateTime.Today.AddDays(1);

        LoadDataAsync();
    }

    private async void LoadDataAsync()
    {
        try
        {
            List<City>? savedCities =
                await _storageService.LoadAsync<List<City>>(LocationsFile);

            if (savedCities != null)
            {
                foreach (City city in savedCities)
                    _cities.Add(city);
            }

            LocationPicker.ItemsSource = _cities;

            List<Activity>? savedActivities =
                await _storageService.LoadAsync<List<Activity>>(ActivitiesFile);

            if (savedActivities != null)
            {
                foreach (Activity activity in savedActivities)
                    _activities.Add(activity);
            }

            await DisplayActivitiesAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);

            await DisplayAlertAsync(
                "Loading error",
                "Unable to load your saved activities.",
                "OK");
        }
    }

    private async void OnSaveActivityClicked(object? sender, EventArgs e)
    {
        string name = ActivityNameEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlertAsync(
                "Missing activity",
                "Please enter an activity name.",
                "OK");
            return;
        }

        if (LocationPicker.SelectedItem is not City selectedCity)
        {
            await DisplayAlertAsync(
                "Missing location",
                "Please select a location.",
                "OK");
            return;
        }

        Activity activity = new()
        {
            Name = name,
            Date = ActivityDatePicker.Date ?? DateTime.Today,
            LocationName = selectedCity.DisplayName,
            Latitude = selectedCity.Latitude,
            Longitude = selectedCity.Longitude,
            Description = ActivityDescriptionEditor.Text ?? ""
        };

        _activities.Add(activity);

        await SaveActivitiesAsync();

        ActivityNameEntry.Text = "";
        ActivityDescriptionEditor.Text = "";
        LocationPicker.SelectedItem = null;

        await DisplayActivitiesAsync();

        await DisplayAlertAsync(
            "Activity saved",
            "Your activity has been added to your planner.",
            "OK");
    }

    private async Task SaveActivitiesAsync()
    {
        await _storageService.SaveAsync(
            ActivitiesFile,
            _activities.ToList());
    }

    private async Task DisplayActivitiesAsync()
    {
        ActivitiesList.Children.Clear();

        foreach (Activity activity in _activities)
        {
            Label weatherLabel = new()
            {
                Text = "Loading weather forecast...",
                TextColor = SecondaryTextColor,
                FontSize = 14
            };

            Border card = new()
            {
                BackgroundColor = CardBackground,
                Stroke = IsDarkMode
                    ? Color.FromArgb("#334155")
                    : Color.FromArgb("#E2E8F0"),
                Padding = 16,
                StrokeShape = new RoundRectangle
                {
                    CornerRadius = 16
                },
                Content = new VerticalStackLayout
                {
                    Spacing = 7,
                    Children =
                    {
                        new Label
                        {
                            Text = activity.Name,
                            FontSize = 18,
                            FontAttributes = FontAttributes.Bold,
                            TextColor = MainTextColor
                        },
                        new Label
                        {
                            Text = activity.LocationName,
                            TextColor = SecondaryTextColor
                        },
                        new Label
                        {
                            Text = activity.Date.ToString("dddd, dd MMMM yyyy"),
                            TextColor = SecondaryTextColor
                        },
                        new Label
                        {
                            Text = activity.Description,
                            TextColor = SecondaryTextColor
                        },
                        new Label
                        {
                            Text = "Weather forecast",
                            FontSize = 16,
                            FontAttributes = FontAttributes.Bold,
                            TextColor = Color.FromArgb("#2563EB")
                        },
                        weatherLabel,
                        CreateRemoveButton(activity)
                    }
                }
            };

            ActivitiesList.Children.Add(card);

            DailyForecast? forecast =
                await _weatherService.GetForecastForDateAsync(
                    activity.Latitude,
                    activity.Longitude,
                    activity.Date);

            if (forecast != null)
            {
                weatherLabel.Text =
                    $"{forecast.GetWeatherDescription()}\n" +
                    $"Highest: {forecast.MaxTemperature:0}°C | " +
                    $"Lowest: {forecast.MinTemperature:0}°C\n" +
                    $"Chance of rain: {forecast.RainProbability}%";

                weatherLabel.TextColor = SecondaryTextColor;
            }
            else
            {
                weatherLabel.Text =
                    "Forecast currently unavailable for this date.";

                weatherLabel.TextColor = SecondaryTextColor;
            }
        }
    }

    private Button CreateRemoveButton(Activity activity)
    {
        Button button = new()
        {
            Text = "Remove activity",
            BackgroundColor = Color.FromArgb("#DC2626"),
            TextColor = Colors.White,
            CornerRadius = 10
        };

        button.Clicked += async (sender, args) =>
        {
            _activities.Remove(activity);

            await SaveActivitiesAsync();

            await DisplayActivitiesAsync();
        };

        return button;
    }
}
