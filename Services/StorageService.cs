
using System.Text.Json;

namespace WeatherStationApp.Services;

public class StorageService
{
    private readonly string _folderPath;

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public StorageService()
    {
        _folderPath = FileSystem.AppDataDirectory;
    }

    public async Task SaveAsync<T>(string fileName, T data)
    {
        string filePath = Path.Combine(_folderPath, fileName);

        string json = JsonSerializer.Serialize(data, _jsonOptions);

        await File.WriteAllTextAsync(filePath, json);
    }

    public async Task<T?> LoadAsync<T>(string fileName)
    {
        string filePath = Path.Combine(_folderPath, fileName);

        if (!File.Exists(filePath))
            return default;

        try
        {
            string json = await File.ReadAllTextAsync(filePath);

            return JsonSerializer.Deserialize<T>(json);
        }
        catch (JsonException)
        {
            return default;
        }
    }
}
