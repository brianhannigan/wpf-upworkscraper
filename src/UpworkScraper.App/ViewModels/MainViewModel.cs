using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UpworkScraper.App.Models;
using UpworkScraper.App.Services;

namespace UpworkScraper.App.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;
    private readonly IScraperRunnerService _runner;
    private readonly ILogStream _logs;

    private CancellationTokenSource? _cts;

    [ObservableProperty]
    private ScraperSettingsModel settings;

    [ObservableProperty]
    private bool isRunning;

    partial void OnIsRunningChanged(bool value)
    {
        StartCommand.NotifyCanExecuteChanged();
    }

    [ObservableProperty]
    private string status = "Ready";

    public ObservableCollection<UpworkJobModel> Results { get; } = new();
    public ObservableCollection<string> LogLines { get; } = new();

    public MainViewModel(ISettingsService settingsService, IScraperRunnerService runner, ILogStream logs)
    {
        _settingsService = settingsService;
        _runner = runner;
        _logs = logs;

        Settings = _settingsService.Load();

        _logs.LineReceived += line =>
        {
            // keep logs bounded so UI stays fast
            App.Current.Dispatcher.Invoke(() =>
            {
                LogLines.Add(line);
                if (LogLines.Count > 2000)
                    LogLines.RemoveAt(0);
            });
        };

        // Give a helpful hint on first launch
        if (string.IsNullOrWhiteSpace(Settings.ToolWorkingDirectory))
            Settings.ToolWorkingDirectory = @"tools\scraper";
    }

    [RelayCommand]
    private void SaveSettings()
    {
        _settingsService.Save(Settings);
        Status = $"Saved settings: {_settingsService.GetSettingsPath()}";
    }

    [RelayCommand]
    private void ReloadSettings()
    {
        Settings = _settingsService.Load();
        Status = "Settings reloaded.";
    }

    [RelayCommand(CanExecute = nameof(CanStart))]
    private async Task StartAsync()
    {
        IsRunning = true;
        Status = "Running...";

        Results.Clear();
        _cts = new CancellationTokenSource();

        // Persist before run so the UI feels reliable
        _settingsService.Save(Settings);

        var result = await _runner.RunAsync(Settings, _logs, _cts.Token);

        if (result.Success && result.Results is not null)
        {
            foreach (var job in result.Results)
                Results.Add(job);

            Status = $"Done. {Results.Count} results.";
        }
        else
        {
            Status = $"Failed: {result.ErrorMessage}";
        }

        IsRunning = false;
        StartCommand.NotifyCanExecuteChanged();
    }

    private bool CanStart() => !IsRunning;

    [RelayCommand]
    private void Cancel()
    {
        if (!IsRunning) return;
        _cts?.Cancel();
        Status = "Cancelling...";
    }
}
