using UpworkScraper.App.Models;

namespace UpworkScraper.App.Services;

public interface IScraperRunnerService
{
    Task<ScraperRunResult> RunAsync(ScraperSettingsModel settings, ILogStream logs, CancellationToken ct);
}
