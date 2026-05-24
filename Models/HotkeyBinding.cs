namespace ResSwitch.Models;

public enum HotkeyAction
{
    Profile,
    DisplayMode,
    OpenWindow,
    SleepDisplays,
    RestorePrevious
}

public sealed class HotkeyBinding
{
    public string Gesture { get; set; } = string.Empty;

    public HotkeyAction Action { get; set; } = HotkeyAction.Profile;

    public string Target { get; set; } = string.Empty;
}
