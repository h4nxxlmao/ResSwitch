using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ResSwitch.Models;
using ResSwitch.Services;

namespace ResSwitch.ViewModels;

public enum SettingsSection
{
    Profiles,
    Displays,
    Games,
    Startup,
    Logs
}

public partial class MainViewModel : ObservableObject
{
    private readonly ConfigService _configService;
    private readonly DisplayService _display;
    private readonly DisplaySwitchService _displaySwitch;
    private readonly StartupManager _startup;
    private readonly ProfileCoordinator _profiles;
    private readonly LogService _log;
    private readonly SemaphoreSlim _configSaveLock = new(1, 1);

    [ObservableProperty]
    private SettingsSection currentSection = SettingsSection.Profiles;

    [ObservableProperty]
    private AppConfig settings = AppConfig.CreateDefault();

    [ObservableProperty]
    private bool launchOnStartup;

    [ObservableProperty]
    private string activeProfileSummary = "Ready";

    public ObservableCollection<ResolutionProfile> Profiles { get; } = [];

    public ObservableCollection<MonitorInfo> Monitors { get; } = [];

    public ObservableCollection<GameBinding> GameBindings { get; } = [];

    public ObservableCollection<string> RecentLogs { get; } = [];

    public string ConfigPath => _configService.ConfigPath;

    public MainViewModel(
        ConfigService configService,
        DisplayService display,
        DisplaySwitchService displaySwitch,
        StartupManager startup,
        ProfileCoordinator profiles,
        LogService log)
    {
        _configService = configService;
        _display = display;
        _displaySwitch = displaySwitch;
        _startup = startup;
        _profiles = profiles;
        _log = log;
    }

    public async Task InitializeAsync(AppConfig config)
    {
        Settings = config;
        LaunchOnStartup = _startup.IsEnabled();
        RefreshCollections();
        RefreshDisplays();
        await RefreshLogsAsync();

        var last = Profiles.FirstOrDefault(p => p.Name.Equals(config.LastProfileName, StringComparison.OrdinalIgnoreCase));
        ActiveProfileSummary = last is null ? "Ready" : $"Last: {last.Summary}";
    }

    [RelayCommand]
    private async Task ApplyProfileAsync(ResolutionProfile profile)
    {
        await RunUiActionAsync(
            async () =>
            {
                await _profiles.ApplyProfileAsync(profile);
                ActiveProfileSummary = profile.Summary;
            },
            "Profile switch failed");
    }

    [RelayCommand]
    private async Task RestorePreviousAsync()
    {
        await RunUiActionAsync(
            async () =>
            {
                await _profiles.TryRestorePreviousStateAsync();
                ActiveProfileSummary = "Restored previous state";
            },
            "Restore failed");
    }

    [RelayCommand]
    private async Task SaveCurrentProfileAsync()
    {
        var snapshot = _display.CaptureCurrent(Settings.PreferredMonitorDeviceName);
        if (snapshot is null)
        {
            await _log.WriteAsync("Save current profile failed", "No active display was available.");
            await RefreshLogsAsync();
            return;
        }

        var profile = snapshot.ToProfile($"Profile {DateTime.Now:HHmm}");
        Settings.Profiles.Add(profile);
        Profiles.Add(profile);
        await _configService.SaveAsync(Settings);
        await _log.WriteAsync("Profile saved", profile.Summary);
        await RefreshLogsAsync();
    }

    [RelayCommand]
    private void RefreshDisplays()
    {
        Monitors.Clear();
        foreach (var monitor in _display.GetMonitors())
        {
            Monitors.Add(monitor);
        }
    }

    [RelayCommand]
    private async Task SetDisplayModeAsync(string modeName)
    {
        if (Enum.TryParse<DisplaySwitchMode>(modeName, true, out var mode))
        {
            await RunUiActionAsync(
                () => _displaySwitch.SwitchAsync(mode),
                "Display mode switch failed");
        }
    }

    [RelayCommand]
    private async Task EnableMonitorAsync(MonitorInfo monitor)
    {
        await RunUiActionAsync(
            async () =>
            {
                await _display.EnableMonitorAsync(monitor.DeviceInstanceId);
                await Task.Delay(1200);
                RefreshDisplays();
                await _log.WriteAsync("Monitor device enabled", monitor.FriendlyName);
            },
            "Could not enable monitor device");
    }

    [RelayCommand]
    private async Task DisableMonitorAsync(MonitorInfo monitor)
    {
        await RunUiActionAsync(
            async () =>
            {
                await _display.DisableMonitorAsync(monitor.DeviceInstanceId);
                await Task.Delay(1200);
                RefreshDisplays();
                await _log.WriteAsync("Monitor device disabled", monitor.FriendlyName);
            },
            "Could not disable monitor device");
    }

    [RelayCommand]
    private async Task TurnOffDisplaysAsync()
    {
        await RunUiActionAsync(
            async () =>
            {
                await _display.TurnOffDisplaysAsync();
                await _log.WriteAsync("Displays powered off");
            },
            "Could not power off displays");
    }

    [RelayCommand]
    private async Task ToggleStartupAsync()
    {
        Settings.LaunchOnStartup = LaunchOnStartup;
        _startup.SetEnabled(LaunchOnStartup, Settings.StartMinimized);
        await SaveConfigAsync();
        ActiveProfileSummary = LaunchOnStartup ? "Startup on" : "Startup off";
    }

    [RelayCommand]
    private async Task SaveConfigAsync()
    {
        await _configService.SaveAsync(Settings);
        await _log.WriteAsync("Config saved");
        await RefreshLogsAsync();
    }

    [RelayCommand]
    private void Minimize()
    {
        System.Windows.Application.Current.MainWindow.WindowState = WindowState.Minimized;
    }

    [RelayCommand]
    private void CloseToTray()
    {
        System.Windows.Application.Current.MainWindow.Hide();
    }

    [RelayCommand]
    private void OpenConfigFolder()
    {
        Directory.CreateDirectory(_configService.ConfigDirectory);
        Process.Start(new ProcessStartInfo
        {
            FileName = _configService.ConfigDirectory,
            UseShellExecute = true
        });
    }

    private void RefreshCollections()
    {
        Profiles.Clear();
        foreach (var profile in Settings.Profiles)
        {
            Profiles.Add(profile);
        }

        GameBindings.Clear();
        foreach (var binding in Settings.GameBindings)
        {
            binding.PropertyChanged -= OnWatchlistItemChanged;
            binding.PropertyChanged += OnWatchlistItemChanged;
            GameBindings.Add(binding);
        }
    }

    private async Task RefreshLogsAsync()
    {
        RecentLogs.Clear();
        foreach (var line in await _log.ReadRecentAsync())
        {
            RecentLogs.Add(line);
        }
    }

    private async Task RunUiActionAsync(Func<Task> action, string failureMessage)
    {
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            ActiveProfileSummary = failureMessage;
            await _log.WriteAsync(failureMessage, ex.Message);
        }
        finally
        {
            await RefreshLogsAsync();
        }
    }

    private async void OnWatchlistItemChanged(object? sender, PropertyChangedEventArgs e)
    {
        await SaveConfigQuietlyAsync();
    }

    private async Task SaveConfigQuietlyAsync()
    {
        await _configSaveLock.WaitAsync();
        try
        {
            await _configService.SaveAsync(Settings);
            await _log.WriteAsync("Watchlist updated");
            await RefreshLogsAsync();
        }
        finally
        {
            _configSaveLock.Release();
        }
    }
}
