
using System.Collections.ObjectModel;
using WeatherStationApp.Models;
using WeatherStationApp.Services;

namespace WeatherStationApp.Views;

public partial class SettingsPage : ContentPage
{
    private readonly StorageService _storageService = new();
    private readonly ObservableCollection<City> _cities = new();

    private const string SettingsFile = "settings.json";
    private const string LocationsFile = "locations.json";

    public SettingsPage()
    {
        InitializeComponent();
        LoadSettingsAsync();
    }

    private async void LoadSettingsAsync()
    {
        try
        {
            // Load saved locations.
            List<City>? savedCities =
                await _storageService.LoadAsync<List<City>>(LocationsFile);

            if (savedCities != null)
            {
                foreach (City city in savedCities)
                    _cities.Add(city);
            }

            DefaultLocationPicker.ItemsSource = _cities;

            // Load saved settings.
            AppSettings? settings =
                await _storageService.LoadAsync<AppSettings>(SettingsFile);

            settings ??= new AppSettings();

            TemperaturePicker.SelectedItem = settings.TemperatureUnit;
            WindSpeedPicker.SelectedItem = settings.WindSpeedUnit;
            ThemePicker.SelectedItem = settings.Theme;

            City? selectedCity = _cities.FirstOrDefault(
                city => city.DisplayName == settings.DefaultLocation);

            if (selectedCity != null)
                DefaultLocationPicker.SelectedItem = selectedCity;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);

            await DisplayAlertAsync(
                "Loading error",
                "Unable to load your settings.",
                "OK");
        }
    }

    private async void OnSaveSettingsClicked(object? sender, EventArgs e)
    {
        if (TemperaturePicker.SelectedItem == null ||
            WindSpeedPicker.SelectedItem == null ||
            ThemePicker.SelectedItem == null ||
            DefaultLocationPicker.SelectedItem is not City selectedCity)
        {
            await DisplayAlertAsync(
                "Missing settings",
                "Please select all four settings before saving.",
                "OK");

            return;
        }

        AppSettings settings = new()
        {
            TemperatureUnit = TemperaturePicker.SelectedItem.ToString()!,
            WindSpeedUnit = WindSpeedPicker.SelectedItem.ToString()!,
            DefaultLocation = selectedCity.DisplayName,
            Theme = ThemePicker.SelectedItem.ToString()!
        };

        await _storageService.SaveAsync(SettingsFile, settings);
        Application.Current!.UserAppTheme =
            settings.Theme == "Dark" ? AppTheme.Dark : AppTheme.Light;

        await DisplayAlertAsync(
            "Settings saved",
            "Your settings have been saved successfully.",
            "OK");
    }
}
