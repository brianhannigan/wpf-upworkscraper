namespace UpworkScraper.App.Models;

public class ScraperSettingsModel
{
    // Runner
    public string PythonExePath { get; set; } = @"python"; // allow system Python by default
    public string ToolWorkingDirectory { get; set; } = @"tools\scraper";

    // Tool inputs
    public string SearchQuery { get; set; } = "WPF MVVM";
    public int MaxResults { get; set; } = 25;

    // Optional (stored locally; not committed)
    public string ApifyToken { get; set; } = "";
}
