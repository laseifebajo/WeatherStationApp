
namespace WeatherStationApp.Models;

public class AppSettings
{
    public string TemperatureUnit { get; set; } = "Celsius";

    public string WindSpeedUnit { get; set; } = "km/h";

    public string DefaultLocation { get; set; } = "Galway, Ireland";

    public string Theme { get; set; } = "Light";
}
