using System.Diagnostics;
using System.Windows.Threading;
using ResSwitch.Models;

namespace ResSwitch.Services;

public sealed class GameMonitorService
{
    private readonly DispatcherTimer _timer;
    private readonly ProfileCoordinator _profiles;
    private readonly LogService _log;
    private AppConfig? _config;
    private GameBinding? _activeBinding;
    private int? _activeProcessId;
    private bool _scanRunning;

    public event EventHandler<AppProfileSwitchEventArgs>? AppProfileSwitching;

    public event EventHandler<AppProfileSwitchEventArgs>? AppProfileRestored;

    public GameMonitorService(ProfileCoordinator profiles, LogService log)
    {
        _profiles = profiles;
        _log = log;
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
        _timer.Tick += async (_, _) => await ScanSafelyAsync();
    }

    public void Start(AppConfig config)
    {
        _config = config;
        _timer.Start();
    }

    public void Stop()
    {
        _timer.Stop();
    }

    private async Task ScanSafelyAsync()
    {
        if (_scanRunning)
        {
            return;
        }

        _scanRunning = true;
        try
        {
            await ScanAsync();
        }
        catch (Exception ex)
        {
            await _log.WriteAsync("Watchlist scan failed", ex.Message);
        }
        finally
        {
            _scanRunning = false;
        }
    }

    private async Task ScanAsync()
    {
        if (_config is null)
        {
            return;
        }

        if (_activeProcessId is not null)
        {
            if (_activeBinding?.IsEnabled == false)
            {
                await _profiles.TryRestorePreviousStateAsync();
                _activeBinding = null;
                _activeProcessId = null;
                return;
            }

            var stillRunning = Process.GetProcesses().Any(p => p.Id == _activeProcessId);
            if (stillRunning)
            {
                return;
            }

            var closedBinding = _activeBinding;
            await _log.WriteAsync("Detected app closed", closedBinding?.DisplayName);
            await _profiles.TryRestorePreviousStateAsync();
            if (closedBinding is not null)
            {
                AppProfileRestored?.Invoke(this, new AppProfileSwitchEventArgs(closedBinding.DisplayName, "Previous display state"));
            }

            _activeBinding = null;
            _activeProcessId = null;
        }

        foreach (var binding in _config.GameBindings.Where(b => b.IsEnabled && !string.IsNullOrWhiteSpace(b.ProcessName)))
        {
            var process = Process.GetProcessesByName(Path.GetFileNameWithoutExtension(binding.ProcessName)).FirstOrDefault();
            if (process is null)
            {
                continue;
            }

            var profile = _config.Profiles.FirstOrDefault(p => p.Name.Equals(binding.ProfileName, StringComparison.OrdinalIgnoreCase));
            if (profile is null)
            {
                await _log.WriteAsync("Detected app has no matching profile", $"{binding.DisplayName} -> {binding.ProfileName}");
                continue;
            }

            _activeBinding = binding;
            _activeProcessId = process.Id;
            await _log.WriteAsync("Detected app", binding.DisplayName);
            AppProfileSwitching?.Invoke(this, new AppProfileSwitchEventArgs(binding.DisplayName, profile.Name));
            await _profiles.ApplyProfileAsync(profile);
            return;
        }
    }
}

public sealed record AppProfileSwitchEventArgs(string AppName, string ProfileName);
