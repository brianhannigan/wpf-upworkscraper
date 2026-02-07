using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using UpworkScraper.App.Services;
using UpworkScraper.App.ViewModels;


namespace UpworkScraper.App;

public partial class App : Application
{
    public static IHost Host { get; private set; } = null!;

    public App()
    {
        Host = Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder()
            .ConfigureServices((ctx, services) =>
            {
                services.AddSingleton<MainViewModel>();
                services.AddSingleton<ISettingsService, SettingsService>();
                services.AddSingleton<IScraperRunnerService, ScraperRunnerService>();
                services.AddSingleton<ILogStream, UiLogStream>();
            })
            .Build();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        await Host.StartAsync();

        var vm = Host.Services.GetRequiredService<MainViewModel>();
        var window = new MainWindow { DataContext = vm };
        window.Show();

        base.OnStartup(e);
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        await Host.StopAsync();
        Host.Dispose();
        base.OnExit(e);
    }
}