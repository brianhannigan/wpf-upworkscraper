using UpworkScraper.App.Models;

namespace UpworkScraper.App.Services;

public interface ISettingsService
{
    ScraperSettingsModel Load();
    void Save(ScraperSettingsModel settings);
    string GetSettingsPath();
}
