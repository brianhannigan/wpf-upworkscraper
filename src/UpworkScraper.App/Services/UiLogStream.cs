namespace UpworkScraper.App.Services;

public class UiLogStream : ILogStream
{
    public event Action<string>? LineReceived;

    public void WriteLine(string line)
    {
        if (string.IsNullOrWhiteSpace(line)) return;
        LineReceived?.Invoke(line);
    }
}
