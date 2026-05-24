using System.Windows;
using ResSwitch.Services;

namespace ResSwitch;

public partial class App : System.Windows.Application
{
    private AppHost? _host;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _host = AppHost.Create(e.Args);
        MainWindow = _host.MainWindow;

        DispatcherUnhandledException += async (_, args) =>
        {
            args.Handled = true;
            await _host.Log.WriteAsync("Unhandled error", args.Exception.ToString());
            await _host.ProfileCoordinator.TryRestorePreviousStateAsync();
        };

        AppDomain.CurrentDomain.ProcessExit += (_, _) =>
        {
            _host?.Tray.Dispose();
            _host?.Hotkeys.Dispose();
        };

        await _host.InitializeAsync();

        if (!_host.StartMinimized)
        {
            _host.MainWindow.Show();
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _host?.Tray.Dispose();
        _host?.Hotkeys.Dispose();
        base.OnExit(e);
    }
}
