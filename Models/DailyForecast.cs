
namespace WeatherStationApp.Models;

public class DailyForecast
{
    public string Date { get; set; } = "";

    public double MaxTemperature { get; set; }

    public double MinTemperature { get; set; }

    public int WeatherCode { get; set; }

    public int RainProbability { get; set; }

    public string GetWeatherDescription()
    {
        return WeatherCode switch
        {
            0 => "Clear sky",
            1 => "Mainly clear",
            2 => "Partly cloudy",
            3 => "Overcast",
            45 or 48 => "Foggy",
            51 or 53 or 55 => "Drizzle",
            61 or 63 or 65 => "Rain",
            71 or 73 or 75 => "Snow",
            80 or 81 or 82 => "Rain showers",
            95 or 96 or 99 => "Thunderstorm",
            _ => "Unknown"
        };
    }

    public string GetWeatherIcon()
    {
        return WeatherCode switch
        {
            0 => "☀️",
            1 => "🌤️",
            2 => "⛅",
            3 => "☁️",
            45 or 48 => "🌫️",
            51 or 53 or 55 => "🌦️",
            61 or 63 or 65 => "🌧️",
            71 or 73 or 75 => "❄️",
            80 or 81 or 82 => "🌧️",
            95 or 96 or 99 => "⛈️",
            _ => "🌡️"
        };
    }
}
