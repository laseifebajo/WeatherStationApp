
using System.Text.Json;
using WeatherStationApp.Models;
using System.Globalization;

namespace WeatherStationApp.Services;

public class WeatherService
{
    private readonly HttpClient _httpClient;
    private readonly StorageService _storageService = new();

    public WeatherService()
    {
        _httpClient = new HttpClient();
    }


    public Task<WeatherData?> GetWeatherAsync()
    {
        // Keep the existing dashboard working with Galway.
        return GetWeatherAsync(53.2707, -9.0568);
    }

    public async Task<WeatherData?> GetWeatherAsync(double latitude, double longitude)
    {
        try
        {
            string lat = latitude.ToString(CultureInfo.InvariantCulture);
            string lon = longitude.ToString(CultureInfo.InvariantCulture);

            string url =
                "https://api.open-meteo.com/v1/forecast" +
                $"?latitude={lat}" +
                $"&longitude={lon}" +
                "&current=temperature_2m,relative_humidity_2m,apparent_temperature,weather_code,wind_speed_10m";

            string response = await _httpClient.GetStringAsync(url);

            using JsonDocument document = JsonDocument.Parse(response);

            JsonElement current = document.RootElement
                .GetProperty("current");

            return new WeatherData
            {
                Temperature = current.GetProperty("temperature_2m").GetDouble(),
                FeelsLike = current.GetProperty("apparent_temperature").GetDouble(),
                Humidity = current.GetProperty("relative_humidity_2m").GetDouble(),
                WindSpeed = current.GetProperty("wind_speed_10m").GetDouble(),
                WeatherCode = current.GetProperty("weather_code").GetInt32()
            };
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Weather request failed: {ex.Message}");

            return null;
        }
    }



    public async Task<List<DailyForecast>?> GetForecastAsync(
        double latitude = 53.2707,
        double longitude = -9.0568)
    {
        string cacheFile =
            $"forecast_{latitude.ToString(CultureInfo.InvariantCulture).Replace("-", "m").Replace(".", "_")}_" +
            $"{longitude.ToString(CultureInfo.InvariantCulture).Replace("-", "m").Replace(".", "_")}.json";

        ForecastCache? cachedForecast = null;

        try
        {
            cachedForecast =
                await _storageService.LoadAsync<ForecastCache>(cacheFile);

            // Reuse cached data if it is less than six hours old.
            if (cachedForecast != null &&
                cachedForecast.RetrievedAt <= DateTime.UtcNow &&
                cachedForecast.RetrievedAt > DateTime.UtcNow.AddHours(-6))
            {
                return cachedForecast.Forecasts;
            }

            string lat = latitude.ToString(CultureInfo.InvariantCulture);
            string lon = longitude.ToString(CultureInfo.InvariantCulture);

            string url =
                "https://api.open-meteo.com/v1/forecast" +
                $"?latitude={lat}" +
                $"&longitude={lon}" +
                "&daily=temperature_2m_max,temperature_2m_min,weather_code,precipitation_probability_max" +
                "&forecast_days=5" +
                "&timezone=Europe%2FLondon";

            string response = await _httpClient.GetStringAsync(url);

            using JsonDocument document = JsonDocument.Parse(response);

            JsonElement daily = document.RootElement.GetProperty("daily");

            var dates = daily.GetProperty("time").EnumerateArray().ToList();
            var maxTemps = daily.GetProperty("temperature_2m_max").EnumerateArray().ToList();
            var minTemps = daily.GetProperty("temperature_2m_min").EnumerateArray().ToList();
            var codes = daily.GetProperty("weather_code").EnumerateArray().ToList();
            var rain = daily.GetProperty("precipitation_probability_max").EnumerateArray().ToList();

            var forecasts = new List<DailyForecast>();

            for (int i = 0; i < dates.Count; i++)
            {
                forecasts.Add(new DailyForecast
                {
                    Date = DateTime.Parse(dates[i].GetString()!)
                        .ToString("ddd", CultureInfo.InvariantCulture),

                    MaxTemperature = maxTemps[i].GetDouble(),
                    MinTemperature = minTemps[i].GetDouble(),
                    WeatherCode = codes[i].GetInt32(),
                    RainProbability = rain[i].ValueKind == JsonValueKind.Null
                        ? 0
                        : rain[i].GetInt32()
                });
            }

            // Save the forecast and retrieval time locally.
            ForecastCache newCache = new()
            {
                Latitude = latitude,
                Longitude = longitude,
                RetrievedAt = DateTime.UtcNow,
                Forecasts = forecasts
            };

            await _storageService.SaveAsync(cacheFile, newCache);

            return forecasts;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Forecast request failed: {ex.Message}");

            // If the API fails, use previously cached data if available.
            if (cachedForecast != null)
                return cachedForecast.Forecasts;

            return null;
        }
    }


    public async Task<List<HourlyForecast>?> GetHourlyForecastAsync(double latitude = 53.2707, double longitude = -9.0568)
    {
        try
        {
            string lat = latitude.ToString(CultureInfo.InvariantCulture);
            string lon = longitude.ToString(CultureInfo.InvariantCulture);

            string url =
                "https://api.open-meteo.com/v1/forecast" +
                $"?latitude={lat}" +
                $"&longitude={lon}" +
                "&hourly=temperature_2m,weather_code,precipitation_probability" +
                "&forecast_days=2" +
                "&timezone=Europe%2FLondon";

            string response = await _httpClient.GetStringAsync(url);

            using JsonDocument document = JsonDocument.Parse(response);

            JsonElement hourly = document.RootElement.GetProperty("hourly");

            var times = hourly.GetProperty("time").EnumerateArray().ToList();
            var temperatures = hourly.GetProperty("temperature_2m").EnumerateArray().ToList();
            var codes = hourly.GetProperty("weather_code").EnumerateArray().ToList();
            var rain = hourly.GetProperty("precipitation_probability").EnumerateArray().ToList();

            var forecasts = new List<HourlyForecast>();

            for (int i = 0; i < times.Count; i++)
            {
                DateTime forecastTime = DateTime.Parse(times[i].GetString()!);

                if (forecastTime < DateTime.Now)
                    continue;

                forecasts.Add(new HourlyForecast
                {
                    Time = forecastTime.ToString("HH:mm"),
                    Temperature = temperatures[i].GetDouble(),
                    WeatherCode = codes[i].GetInt32(),
                    RainProbability = rain[i].ValueKind == JsonValueKind.Null
                        ? 0
                        : rain[i].GetInt32()
                });

                if (forecasts.Count == 6)
                    break;
            }

            return forecasts;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Hourly forecast request failed: {ex.Message}");

            return null;
        }
    }

    public async Task<DailyForecast?> GetForecastForDateAsync(
        double latitude,
        double longitude,
        DateTime selectedDate)
    {
        try
        {
            string lat = latitude.ToString(CultureInfo.InvariantCulture);
            string lon = longitude.ToString(CultureInfo.InvariantCulture);

            string url =
                "https://api.open-meteo.com/v1/forecast" +
                $"?latitude={lat}" +
                $"&longitude={lon}" +
                "&daily=temperature_2m_max,temperature_2m_min,weather_code,precipitation_probability_max" +
                "&forecast_days=16" +
                "&timezone=auto";

            string response = await _httpClient.GetStringAsync(url);

            using JsonDocument document = JsonDocument.Parse(response);

            JsonElement daily = document.RootElement.GetProperty("daily");

            var dates = daily.GetProperty("time").EnumerateArray().ToList();
            var maxTemps = daily.GetProperty("temperature_2m_max").EnumerateArray().ToList();
            var minTemps = daily.GetProperty("temperature_2m_min").EnumerateArray().ToList();
            var codes = daily.GetProperty("weather_code").EnumerateArray().ToList();
            var rain = daily.GetProperty("precipitation_probability_max").EnumerateArray().ToList();

            for (int i = 0; i < dates.Count; i++)
            {
                DateTime forecastDate = DateTime.Parse(dates[i].GetString()!);

                if (forecastDate.Date == selectedDate.Date)
                {
                    return new DailyForecast
                    {
                        Date = forecastDate.ToString("ddd, dd MMM", CultureInfo.InvariantCulture),
                        MaxTemperature = maxTemps[i].GetDouble(),
                        MinTemperature = minTemps[i].GetDouble(),
                        WeatherCode = codes[i].GetInt32(),
                        RainProbability = rain[i].ValueKind == JsonValueKind.Null
                            ? 0
                            : rain[i].GetInt32()
                    };
                }
            }

            // The selected date is outside the available forecast.
            return null;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Activity weather forecast failed: {ex.Message}");

            return null;
        }
    }



}
