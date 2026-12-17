
namespace WeatherStationApp.Models;

public class City
{
    public string Name { get; set; } = "";

    public string Country { get; set; } = "";

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public bool IsFavourite { get; set; }

    public string DisplayName => $"{Name}, {Country}";

    public string FavouriteText => IsFavourite ? "★" : "☆";
}
