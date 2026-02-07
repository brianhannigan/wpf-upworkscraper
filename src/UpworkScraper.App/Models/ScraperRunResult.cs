namespace UpworkScraper.App.Models;

public class ScraperRunResult
{
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
    public IReadOnlyList<UpworkJobModel>? Results { get; init; }

    public static ScraperRunResult Ok(IReadOnlyList<UpworkJobModel> results) => new() { Success = true, Results = results };
    public static ScraperRunResult Fail(string message) => new() { Success = false, ErrorMessage = message };
}
