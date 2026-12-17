
namespace WeatherStationApp.Models;

public class Activity
{
    public string Name { get; set; } = "";

    public DateTime Date { get; set; }

    public string LocationName { get; set; } = "";

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public string Description { get; set; } = "";
}
