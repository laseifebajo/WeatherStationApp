
using System.Collections.ObjectModel;
using System.Text.Json;
using WeatherStationApp.Models;
using WeatherStationApp.Services;

namespace WeatherStationApp.Views;

public partial class LocationsPage : ContentPage
{
    private readonly ObservableCollection<City> _cities = new();
    private readonly StorageService _storageService = new();

    private static readonly HttpClient _httpClient = new();

    private const string StorageFileName = "locations.json";

    public LocationsPage()
    {
        InitializeComponent();

        CitiesList.ItemsSource = _cities;

        LoadCitiesAsync();
    }

    private async void LoadCitiesAsync()
    {
        try
        {
            List<City>? savedCities =
                await _storageService.LoadAsync<List<City>>(StorageFileName);

            if (savedCities != null && savedCities.Count > 0)
            {
                foreach (City city in savedCities)
                    _cities.Add(city);
            }
            else
            {
                _cities.Add(new City
                {
                    Name = "Galway",
                    Country = "Ireland",
                    Latitude = 53.2707,
                    Longitude = -9.0568,
                    IsFavourite = true
                });

                await SaveCitiesAsync();
            }
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "Storage error",
                "Unable to load saved locations.",
                "OK");
        }
    }

    private async Task SaveCitiesAsync()
    {
        await _storageService.SaveAsync(
            StorageFileName,
            _cities.ToList());
    }

    private async void OnAddCityClicked(object? sender, EventArgs e)
    {
        string cityName = CityEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(cityName))
        {
            await DisplayAlertAsync(
                "Missing city",
                "Please enter a city name.",
                "OK");
            return;
        }

        try
        {
            string url =
                $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(cityName)}&count=10&language=en&format=json";

            string response = await _httpClient.GetStringAsync(url);

            using JsonDocument document = JsonDocument.Parse(response);

            if (!document.RootElement.TryGetProperty(
                "results", out JsonElement results) ||
                results.GetArrayLength() == 0)
            {
                await DisplayAlertAsync(
                    "No results",
                    $"No locations found for {cityName}.",
                    "OK");
                return;
            }

            List<City> matchingCities = new();

            foreach (JsonElement result in results.EnumerateArray())
            {
                matchingCities.Add(new City
                {
                    Name = result.GetProperty("name").GetString() ?? cityName,
                    Country = result.TryGetProperty(
                        "country", out JsonElement country)
                            ? country.GetString() ?? "Unknown"
                            : "Unknown",
                    Latitude = result.GetProperty("latitude").GetDouble(),
                    Longitude = result.GetProperty("longitude").GetDouble()
                });
            }

            string[] cityOptions = matchingCities
                .Select(city => city.DisplayName)
                .ToArray();

            string selectedCity = await DisplayActionSheetAsync(
                "Choose a location",
                "Cancel",
                null,
                cityOptions);

            City? cityToAdd = matchingCities.FirstOrDefault(
                city => city.DisplayName == selectedCity);

            if (cityToAdd == null)
                return;

            bool alreadyExists = _cities.Any(city =>
                city.Latitude == cityToAdd.Latitude &&
                city.Longitude == cityToAdd.Longitude);

            if (alreadyExists)
            {
                await DisplayAlertAsync(
                    "Already added",
                    "This location is already in your list.",
                    "OK");
                return;
            }

            _cities.Add(cityToAdd);

            await SaveCitiesAsync();

            CityEntry.Text = "";

            await DisplayAlertAsync(
                "Location added",
                $"{cityToAdd.DisplayName} has been added successfully.",
                "OK");
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "Search error",
                "Unable to search for locations. Check your internet connection and try again.",
                "OK");
        }
    }

    private async void OnFavouriteClicked(object? sender, EventArgs e)
    {
        if (sender is Button button &&
            button.BindingContext is City city)
        {
            city.IsFavourite = !city.IsFavourite;

            int index = _cities.IndexOf(city);

            if (index >= 0)
                _cities[index] = city;

            await SaveCitiesAsync();
        }
    }

    private async void OnRemoveCityClicked(object? sender, EventArgs e)
    {
        if (sender is Button button &&
            button.BindingContext is City city)
        {
            _cities.Remove(city);

            await SaveCitiesAsync();
        }
    }
}
