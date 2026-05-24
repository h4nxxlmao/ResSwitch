using ResSwitch.Models;

namespace ResSwitch.Services;

public sealed class ProfileCoordinator
{
    private readonly DisplayService _display;
    private readonly ConfigService _configService;
    private readonly LogService _log;
    private AppConfig? _config;
    private DisplaySnapshot? _previousSnapshot;

    public ProfileCoordinator(DisplayService display, ConfigService configService, LogService log)
    {
        _display = display;
        _configService = configService;
        _log = log;
    }

    public void AttachConfig(AppConfig config)
    {
        _config = config;
    }

    public async Task ApplyProfileAsync(ResolutionProfile profile, bool capturePrevious = true)
    {
        EnsureConfig();
        if (capturePrevious)
        {
            _previousSnapshot = _display.CaptureCurrent(profile.MonitorDeviceName);
        }

        await _display.ApplyProfileAsync(profile, _config!.PreferredMonitorDeviceName);
        _config.LastProfileName = profile.Name;
        await _configService.SaveAsync(_config);
        await _log.WriteAsync("Profile switched", profile.Summary);
    }

    public async Task TryRestorePreviousStateAsync()
    {
        if (_previousSnapshot is null)
        {
            return;
        }

        try
        {
            await _display.ApplyProfileAsync(_previousSnapshot.ToProfile("Previous"));
            await _log.WriteAsync("Previous display state restored", $"{_previousSnapshot.Width}x{_previousSnapshot.Height} @ {_previousSnapshot.RefreshRate} Hz");
        }
        catch (Exception ex)
        {
            await _log.WriteAsync("Previous display state restore failed", ex.Message);
        }
    }

    private void EnsureConfig()
    {
        if (_config is null)
        {
            throw new InvalidOperationException("Profile coordinator has no configuration.");
        }
    }
}
