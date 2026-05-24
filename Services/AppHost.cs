using ResSwitch.Models;
using ResSwitch.ViewModels;
using System.Windows.Interop;

namespace ResSwitch.Services;

public sealed class AppHost
{
    private readonly ConfigService _configService;
    private readonly DisplayService _display;
    private readonly DisplaySwitchService _displaySwitch;
    private readonly StartupManager _startup;
    private readonly GameMonitorService _gameMonitor;
    private readonly string[] _args;

    private AppHost(
        string[] args,
        MainWindow mainWindow,
        MainViewModel viewModel,
        ConfigService configService,
        DisplayService display,
        DisplaySwitchService displaySwitch,
        StartupManager startup,
        ProfileCoordinator profileCoordinator,
        GameMonitorService gameMonitor,
        LogService log,
        HotkeyManager hotkeys)
    {
        _args = args;
        MainWindow = mainWindow;
        ViewModel = viewModel;
        _configService = configService;
        _display = display;
        _displaySwitch = displaySwitch;
        _startup = startup;
        ProfileCoordinator = profileCoordinator;
        _gameMonitor = gameMonitor;
        Log = log;
        Hotkeys = hotkeys;
    }

    public MainWindow MainWindow { get; }

    public MainViewModel ViewModel { get; }

    public ProfileCoordinator ProfileCoordinator { get; }

    public LogService Log { get; }

    public HotkeyManager Hotkeys { get; }

    public TrayService Tray { get; private set; } = null!;

    public bool StartMinimized { get; private set; }

    public static AppHost Create(string[] args)
    {
        var config = new ConfigService();
        var log = new LogService(config);
        var display = new DisplayService();
        var displaySwitch = new DisplaySwitchService(log);
        var startup = new StartupManager();
        var profileCoordinator = new ProfileCoordinator(display, config, log);
        var gameMonitor = new GameMonitorService(profileCoordinator, log);
        var hotkeys = new HotkeyManager();
        var viewModel = new MainViewModel(config, display, displaySwitch, startup, profileCoordinator, log);
        var mainWindow = new MainWindow { DataContext = viewModel };

        return new AppHost(args, mainWindow, viewModel, config, display, displaySwitch, startup, profileCoordinator, gameMonitor, log, hotkeys);
    }

    public async Task InitializeAsync()
    {
        var config = await _configService.LoadAsync();
        ProfileCoordinator.AttachConfig(config);
        await ViewModel.InitializeAsync(config);
        Tray = new TrayService(MainWindow, ProfileCoordinator, _display, _displaySwitch, _startup, _configService, config);
        _gameMonitor.AppProfileSwitching += (_, e) =>
            Tray.ShowNotification("ResSwitch", $"{e.AppName} detected, switching to {e.ProfileName}.");
        _gameMonitor.AppProfileRestored += (_, e) =>
            Tray.ShowNotification("ResSwitch", $"{e.AppName} closed, restoring your display.");
        StartMinimized = config.StartMinimized || _args.Any(a => a.Equals("--minimized", StringComparison.OrdinalIgnoreCase));

        new WindowInteropHelper(MainWindow).EnsureHandle();
        Hotkeys.Attach(MainWindow, BuildHotkeyBindings(config));

        Hotkeys.HotkeyPressed += async (_, binding) => await HandleHotkeyAsync(config, binding);
        _gameMonitor.Start(config);
        await Log.WriteAsync("ResSwitch started");
    }

    private static IEnumerable<HotkeyBinding> BuildHotkeyBindings(AppConfig config)
    {
        var seenGestures = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var profile in config.Profiles.Where(p => !string.IsNullOrWhiteSpace(p.Hotkey)))
        {
            if (seenGestures.Add(profile.Hotkey!))
            {
                yield return new HotkeyBinding { Gesture = profile.Hotkey!, Action = HotkeyAction.Profile, Target = profile.Name };
            }
        }

        foreach (var binding in config.Hotkeys)
        {
            if (seenGestures.Add(binding.Gesture))
            {
                yield return binding;
            }
        }
    }

    private async Task HandleHotkeyAsync(AppConfig config, HotkeyBinding binding)
    {
        if (binding.Action == HotkeyAction.Profile)
        {
            var profile = config.Profiles.FirstOrDefault(p => p.Name.Equals(binding.Target, StringComparison.OrdinalIgnoreCase));
            if (profile is not null)
            {
                await ProfileCoordinator.ApplyProfileAsync(profile);
            }

            return;
        }

        if (binding.Action == HotkeyAction.OpenWindow)
        {
            Tray.ShowWindow();
            await Log.WriteAsync("Hotkey", "Opened ResSwitch");
            return;
        }

        if (binding.Action == HotkeyAction.SleepDisplays)
        {
            await _display.TurnOffDisplaysAsync();
            await Log.WriteAsync("Hotkey", "Slept displays");
            return;
        }

        if (binding.Action == HotkeyAction.RestorePrevious)
        {
            await ProfileCoordinator.TryRestorePreviousStateAsync();
            await Log.WriteAsync("Hotkey", "Restored previous display");
            return;
        }

        if (binding.Action == HotkeyAction.DisplayMode && Enum.TryParse<DisplaySwitchMode>(binding.Target, true, out var mode))
        {
            await _displaySwitch.SwitchAsync(mode);
        }
    }
}
