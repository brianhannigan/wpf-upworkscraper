using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using UpworkScraper.App.Services;
using UpworkScraper.App.ViewModels;

namespace UpworkScraper.App;

public partial class App : Application
{
    public static IHost HostInstance { get; private set; } = null!;

    public App()
    {
        HostInstance = Host.CreateDefaultBuilder()
            .ConfigureServices(services =>
            {
                // ViewModels
                services.AddSingleton<MainViewModel>();

                // Services
                services.AddSingleton<ISettingsService, SettingsService>();
                services.AddSingleton<IScraperRunnerService, ScraperRunnerService>();
                services.AddSingleton<ILogStream, UiLogStream>();
            })
            .Build();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        await HostInstance.StartAsync();

        var vm = HostInstance.Services.GetRequiredService<MainViewModel>();
        var window = new MainWindow { DataContext = vm };
        window.Show();

        base.OnStartup(e);
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        await HostInstance.StopAsync();
        HostInstance.Dispose();
        base.OnExit(e);
    }
}
