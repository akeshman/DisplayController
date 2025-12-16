using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using DisplayController.Services;
using DisplayController.ViewModels;
using DisplayController.Views;

namespace DisplayController;

public partial class App : Application
{
    // Shared services
    public static SettingsService Settings { get; } = new();
    public static DisplayHttpServer Server { get; private set; } = null!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        Server = new DisplayHttpServer(Settings);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel()
            };

            // Start server on desktop
            if (Settings.AutoStart)
            {
                _ = Server.StartAsync();
            }
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = new MainView
            {
                DataContext = new MainViewModel()
            };

            // Start server on mobile
            if (Settings.AutoStart)
            {
                _ = Server.StartAsync();
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}
