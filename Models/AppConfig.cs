using CommunityToolkit.Mvvm.ComponentModel;

namespace ResSwitch.Models;

public partial class AppConfig : ObservableObject
{
    [ObservableProperty]
    private bool startMinimized = true;

    [ObservableProperty]
    private bool launchOnStartup;

    [ObservableProperty]
    private bool restorePreviousOnExit = true;

    [ObservableProperty]
    private string preferredMonitorDeviceName = string.Empty;

    [ObservableProperty]
    private string? lastProfileName;

    public List<ResolutionProfile> Profiles { get; set; } = [];

    public List<GameBinding> GameBindings { get; set; } = [];

    public List<HotkeyBinding> Hotkeys { get; set; } = [];

    public static AppConfig CreateDefault()
    {
        return new AppConfig
        {
            StartMinimized = true,
            Profiles =
            [
                new() { Name = "Native 144", Width = 1920, Height = 1080, RefreshRate = 144, Hotkey = "F9" },
                new() { Name = "Stretched 144", Width = 1280, Height = 1024, RefreshRate = 144, Hotkey = "F10" }
            ],
            GameBindings =
            [
                new() { DisplayName = "Valorant", ProcessName = "VALORANT-Win64-Shipping", ProfileName = "Stretched 144", IsEnabled = true },
                new() { DisplayName = "Roblox", ProcessName = "RobloxPlayerBeta", ProfileName = "Native 144", IsEnabled = true },
                new() { DisplayName = "Visual Studio", ProcessName = "devenv", ProfileName = "Native 144", IsEnabled = true },
                new() { DisplayName = "VS Code", ProcessName = "Code", ProfileName = "Native 144", IsEnabled = true }
            ],
            Hotkeys =
            [
                new() { Gesture = "Ctrl+Alt+R", Action = HotkeyAction.OpenWindow, Target = "Window" },
                new() { Gesture = "Ctrl+Alt+S", Action = HotkeyAction.SleepDisplays, Target = "Displays" },
                new() { Gesture = "Ctrl+Alt+B", Action = HotkeyAction.RestorePrevious, Target = "Previous" },
                new() { Gesture = "Ctrl+Alt+1", Action = HotkeyAction.DisplayMode, Target = "Internal" }
            ]
        };
    }
}
