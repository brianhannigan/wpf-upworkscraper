namespace UpworkScraper.App.Services;

public interface ILogStream
{
    event Action<string> LineReceived;
    void WriteLine(string line);
}
