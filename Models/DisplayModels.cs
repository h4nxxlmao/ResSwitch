namespace ResSwitch.Models;

public enum DisplaySwitchMode
{
    Internal,
    Extend,
    Duplicate,
    External
}

public sealed class DisplayModeInfo
{
    public int Width { get; init; }

    public int Height { get; init; }

    public int RefreshRate { get; init; }

    public int BitsPerPixel { get; init; }

    public string Summary => $"{Width}x{Height} @ {RefreshRate} Hz";
}

public sealed class MonitorInfo
{
    public string DeviceName { get; init; } = string.Empty;

    public string DeviceInstanceId { get; init; } = string.Empty;

    public string FriendlyName { get; init; } = string.Empty;

    public string Location { get; init; } = string.Empty;

    public bool IsPrimary { get; init; }

    public bool IsActive { get; init; }

    public bool IsDeviceEnabled { get; init; } = true;

    public DisplayModeInfo? CurrentMode { get; init; }

    public IReadOnlyList<DisplayModeInfo> Modes { get; init; } = [];

    public string CurrentModeSummary => CurrentMode is null ? "Inactive" : CurrentMode.Summary;

    public string StatusSummary => !IsDeviceEnabled ? "Disabled" : IsPrimary ? "Primary" : IsActive ? "Active" : "Ready";
}
