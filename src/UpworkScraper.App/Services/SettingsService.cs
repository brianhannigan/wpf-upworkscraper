using System.Text.Json;
using UpworkScraper.App.Models;
using System;
using System.IO;
using System.Text.Json;


namespace UpworkScraper.App.Services;

public class SettingsService : ISettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public ScraperSettingsModel Load()
    {
        var path = GetSettingsPath();
        if (!File.Exists(path))
            return new ScraperSettingsModel();

        try
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<ScraperSettingsModel>(json, JsonOptions)
                   ?? new ScraperSettingsModel();
        }
        catch
        {
            // If corrupted, fall back safely.
            return new ScraperSettingsModel();
        }
    }

    public void Save(ScraperSettingsModel settings)
    {
        var path = GetSettingsPath();
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var json = JsonSerializer.Serialize(settings, JsonOptions);
        File.WriteAllText(path, json);
    }

    public string GetSettingsPath()
    {
        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "UpworkScraperOrchestrator");
        return Path.Combine(dir, "settings.json");
    }
}
