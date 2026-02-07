namespace UpworkScraper.Core;

/// <summary>
/// Shared domain model (useful if you later add a CLI, API, or tests).
/// </summary>
public record UpworkJobRecord(
    string Title,
    string Url,
    string Budget,
    string PostedAt,
    string Summary);
