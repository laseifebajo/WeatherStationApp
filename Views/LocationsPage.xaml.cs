
using System.Collections.ObjectModel;
using WeatherStationApp.Models;

namespace WeatherStationApp.Views;

public partial class LocationsPage : ContentPage
{
    private ObservableCollection<City> _cities = new();

    public LocationsPage()
    {
        InitializeComponent();

        _cities.Add(new City
        {
            Name = "Galway",
            Country = "Ireland",
            Latitude = 53.2707,
            Longitude = -9.0568,
            IsFavourite = true
        });

        CitiesList.ItemsSource = _cities;
    }

    private async void OnAddCityClicked(object sender, EventArgs e)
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

        await DisplayAlertAsync(
            "City lookup",
            "We'll connect city searching to a location service next.",
            "OK");
    }

    private void OnFavouriteClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is City city)
        {
            city.IsFavourite = !city.IsFavourite;

            int index = _cities.IndexOf(city);
            _cities[index] = city;
        }
    }

    private void OnRemoveCityClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is City city)
        {
            _cities.Remove(city);
        }
    }
}
