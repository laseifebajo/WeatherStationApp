
namespace WeatherStationApp.Models;

public class ForecastCache
{
    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public DateTime RetrievedAt { get; set; }

    public List<DailyForecast> Forecasts { get; set; } = new();
}
