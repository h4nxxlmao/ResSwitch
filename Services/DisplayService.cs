using ResSwitch.Interop;
using ResSwitch.Models;

namespace ResSwitch.Services;

public sealed class DisplayService
{
    private const int HwndBroadcast = 0xffff;
    private const int WmSysCommand = 0x0112;
    private const int ScMonitorPower = 0xF170;
    private const int MonitorPowerOff = 2;

    private readonly PnpDeviceService _pnpDevices;

    public DisplayService()
        : this(new PnpDeviceService())
    {
    }

    public DisplayService(PnpDeviceService pnpDevices)
    {
        _pnpDevices = pnpDevices;
    }

    public IReadOnlyList<MonitorInfo> GetMonitors()
    {
        var monitors = new List<MonitorInfo>();
        var pnpMonitors = _pnpDevices.GetMonitorDevices();
        var matchedPnpIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (uint index = 0; ; index++)
        {
            var device = new NativeDisplay.DisplayDevice { cb = Environment.Is64BitProcess ? 840 : 424 };
            if (!NativeDisplay.EnumDisplayDevices(null, index, ref device, 0))
            {
                break;
            }

            if (device.StateFlags.HasFlag(DisplayDeviceStateFlags.MirroringDriver))
            {
                continue;
            }

            var current = GetCurrentMode(device.DeviceName);
            var displayMonitor = GetDisplayMonitor(device.DeviceName);
            var pnpMonitor = FindPnpMonitor(displayMonitor?.DeviceID, pnpMonitors);
            if (!string.IsNullOrWhiteSpace(pnpMonitor?.InstanceId))
            {
                matchedPnpIds.Add(pnpMonitor.InstanceId);
            }

            monitors.Add(new MonitorInfo
            {
                DeviceName = device.DeviceName,
                DeviceInstanceId = pnpMonitor?.InstanceId ?? string.Empty,
                FriendlyName = pnpMonitor?.Name ?? GetMonitorFriendlyName(device),
                Location = pnpMonitor?.Location ?? string.Empty,
                IsActive = device.StateFlags.HasFlag(DisplayDeviceStateFlags.AttachedToDesktop),
                IsPrimary = device.StateFlags.HasFlag(DisplayDeviceStateFlags.PrimaryDevice),
                IsDeviceEnabled = pnpMonitor?.IsEnabled ?? true,
                CurrentMode = current,
                Modes = GetAvailableModes(device.DeviceName)
            });
        }

        foreach (var pnpMonitor in pnpMonitors.Where(m => !matchedPnpIds.Contains(m.InstanceId)))
        {
            monitors.Add(new MonitorInfo
            {
                DeviceInstanceId = pnpMonitor.InstanceId,
                FriendlyName = pnpMonitor.Name,
                Location = pnpMonitor.Location,
                IsDeviceEnabled = pnpMonitor.IsEnabled
            });
        }

        return monitors;
    }

    public DisplaySnapshot? CaptureCurrent(string? deviceName = null)
    {
        var monitor = ResolveMonitor(deviceName);
        if (monitor?.CurrentMode is null)
        {
            return null;
        }

        return new DisplaySnapshot
        {
            DeviceName = monitor.DeviceName,
            Width = monitor.CurrentMode.Width,
            Height = monitor.CurrentMode.Height,
            RefreshRate = monitor.CurrentMode.RefreshRate,
            BitsPerPixel = monitor.CurrentMode.BitsPerPixel
        };
    }

    public Task ApplyProfileAsync(ResolutionProfile profile, string? fallbackDeviceName = null)
    {
        var deviceName = ResolveDeviceName(profile.MonitorDeviceName, fallbackDeviceName);
        if (string.IsNullOrWhiteSpace(deviceName))
        {
            throw new InvalidOperationException("No active monitor was found.");
        }

        var devMode = NativeDisplay.DevMode.Create();
        if (!NativeDisplay.EnumDisplaySettings(deviceName, NativeDisplay.EnumCurrentSettings, ref devMode))
        {
            throw new InvalidOperationException($"Could not read current display settings for {deviceName}.");
        }

        devMode.dmPelsWidth = profile.Width;
        devMode.dmPelsHeight = profile.Height;
        devMode.dmDisplayFrequency = profile.RefreshRate;
        devMode.dmBitsPerPel = profile.BitsPerPixel;
        devMode.dmFields = NativeDisplay.DmPelsWidth
            | NativeDisplay.DmPelsHeight
            | NativeDisplay.DmDisplayFrequency
            | NativeDisplay.DmBitsPerPel;

        var result = NativeDisplay.ChangeDisplaySettingsEx(deviceName, ref devMode, IntPtr.Zero, NativeDisplay.CdsUpdateRegistry, IntPtr.Zero);
        if (result != NativeDisplay.DispChangeSuccessful)
        {
            throw new InvalidOperationException($"Windows rejected the display mode ({result}).");
        }

        return Task.CompletedTask;
    }

    public Task TurnOffDisplaysAsync()
    {
        NativeDisplay.SendMessage(new IntPtr(HwndBroadcast), WmSysCommand, new IntPtr(ScMonitorPower), new IntPtr(MonitorPowerOff));
        return Task.CompletedTask;
    }

    public Task DisableMonitorAsync(string deviceInstanceId)
    {
        return _pnpDevices.DisableMonitorAsync(deviceInstanceId);
    }

    public Task EnableMonitorAsync(string deviceInstanceId)
    {
        return _pnpDevices.EnableMonitorAsync(deviceInstanceId);
    }

    private MonitorInfo? ResolveMonitor(string? deviceName)
    {
        var monitors = GetMonitors();
        return string.IsNullOrWhiteSpace(deviceName)
            ? monitors.FirstOrDefault(m => m.IsPrimary) ?? monitors.FirstOrDefault(m => m.IsActive)
            : monitors.FirstOrDefault(m => m.DeviceName.Equals(deviceName, StringComparison.OrdinalIgnoreCase));
    }

    private string? ResolveDeviceName(string? profileDeviceName, string? fallbackDeviceName)
    {
        if (!string.IsNullOrWhiteSpace(profileDeviceName))
        {
            return profileDeviceName;
        }

        if (!string.IsNullOrWhiteSpace(fallbackDeviceName))
        {
            return fallbackDeviceName;
        }

        return ResolveMonitor(null)?.DeviceName;
    }

    private static DisplayModeInfo? GetCurrentMode(string deviceName)
    {
        var mode = NativeDisplay.DevMode.Create();
        return NativeDisplay.EnumDisplaySettings(deviceName, NativeDisplay.EnumCurrentSettings, ref mode)
            ? ToMode(mode)
            : null;
    }

    private static string GetMonitorFriendlyName(NativeDisplay.DisplayDevice adapter)
    {
        var monitor = new NativeDisplay.DisplayDevice { cb = Environment.Is64BitProcess ? 840 : 424 };
        if (NativeDisplay.EnumDisplayDevices(adapter.DeviceName, 0, ref monitor, 0)
            && !string.IsNullOrWhiteSpace(monitor.DeviceString))
        {
            return monitor.DeviceString;
        }

        return string.IsNullOrWhiteSpace(adapter.DeviceString) ? adapter.DeviceName : adapter.DeviceString;
    }

    private static NativeDisplay.DisplayDevice? GetDisplayMonitor(string adapterName)
    {
        var monitor = new NativeDisplay.DisplayDevice { cb = Environment.Is64BitProcess ? 840 : 424 };
        return NativeDisplay.EnumDisplayDevices(adapterName, 0, ref monitor, 0) ? monitor : null;
    }

    private static PnpDeviceInfo? FindPnpMonitor(string? displayDeviceId, IReadOnlyList<PnpDeviceInfo> pnpMonitors)
    {
        if (pnpMonitors.Count == 0)
        {
            return null;
        }

        if (pnpMonitors.Count == 1)
        {
            return pnpMonitors[0];
        }

        var hardwareId = GetHardwareId(displayDeviceId);
        if (string.IsNullOrWhiteSpace(hardwareId))
        {
            return pnpMonitors.FirstOrDefault(m => m.IsEnabled) ?? pnpMonitors[0];
        }

        return pnpMonitors.FirstOrDefault(m => m.InstanceId.Contains(hardwareId, StringComparison.OrdinalIgnoreCase))
            ?? pnpMonitors.FirstOrDefault(m => m.IsEnabled)
            ?? pnpMonitors[0];
    }

    private static string GetHardwareId(string? deviceId)
    {
        if (string.IsNullOrWhiteSpace(deviceId))
        {
            return string.Empty;
        }

        var parts = deviceId.Split('\\', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return parts.Length > 1 ? parts[1] : string.Empty;
    }

    private static IReadOnlyList<DisplayModeInfo> GetAvailableModes(string deviceName)
    {
        var modes = new List<DisplayModeInfo>();
        for (var index = 0; ; index++)
        {
            var mode = NativeDisplay.DevMode.Create();
            if (!NativeDisplay.EnumDisplaySettings(deviceName, index, ref mode))
            {
                break;
            }

            var info = ToMode(mode);
            if (!modes.Any(m => m.Width == info.Width && m.Height == info.Height && m.RefreshRate == info.RefreshRate))
            {
                modes.Add(info);
            }
        }

        return modes
            .OrderByDescending(m => m.Width)
            .ThenByDescending(m => m.Height)
            .ThenByDescending(m => m.RefreshRate)
            .ToArray();
    }

    private static DisplayModeInfo ToMode(NativeDisplay.DevMode mode)
    {
        return new DisplayModeInfo
        {
            Width = mode.dmPelsWidth,
            Height = mode.dmPelsHeight,
            RefreshRate = mode.dmDisplayFrequency,
            BitsPerPixel = mode.dmBitsPerPel
        };
    }
}
