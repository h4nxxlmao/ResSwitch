using System.Drawing;
using System.Windows;
using ResSwitch.Models;
using Forms = System.Windows.Forms;

namespace ResSwitch.Services;

public sealed class TrayService : IDisposable
{
    private readonly Forms.NotifyIcon _notifyIcon = new();
    private readonly MainWindow _window;
    private readonly ProfileCoordinator _profiles;
    private readonly DisplayService _display;
    private readonly DisplaySwitchService _displaySwitch;
    private readonly StartupManager _startup;
    private readonly ConfigService _configService;
    private readonly AppConfig _config;

    public TrayService(MainWindow window, ProfileCoordinator profiles, DisplayService display, DisplaySwitchService displaySwitch, StartupManager startup, ConfigService configService, AppConfig config)
    {
        _window = window;
        _profiles = profiles;
        _display = display;
        _displaySwitch = displaySwitch;
        _startup = startup;
        _configService = configService;
        _config = config;

        _notifyIcon.Icon = SystemIcons.Application;
        _notifyIcon.Text = "ResSwitch";
        _notifyIcon.Visible = true;
        _notifyIcon.DoubleClick += (_, _) => ShowWindow();
        RebuildMenu();
    }

    public void RebuildMenu()
    {
        var menu = new Forms.ContextMenuStrip
        {
            BackColor = Color.FromArgb(20, 20, 20),
            ForeColor = Color.White,
            ShowImageMargin = false
        };

        menu.Items.Add("Open ResSwitch", null, (_, _) => ShowWindow());
        menu.Items.Add("Sleep screens", null, async (_, _) => await _display.TurnOffDisplaysAsync());
        menu.Items.Add(new Forms.ToolStripSeparator());

        var profilesMenu = new Forms.ToolStripMenuItem("Profiles");
        foreach (var profile in _config.Profiles)
        {
            profilesMenu.DropDownItems.Add(profile.Summary, null, async (_, _) => await _profiles.ApplyProfileAsync(profile));
        }

        menu.Items.Add(profilesMenu);

        var modesMenu = new Forms.ToolStripMenuItem("Modes");
        foreach (var mode in Enum.GetValues<DisplaySwitchMode>())
        {
            modesMenu.DropDownItems.Add(mode.ToString(), null, async (_, _) => await _displaySwitch.SwitchAsync(mode));
        }

        menu.Items.Add(modesMenu);

        var monitorsMenu = new Forms.ToolStripMenuItem("Outputs");
        foreach (var monitor in _display.GetMonitors())
        {
            var monitorMenu = new Forms.ToolStripMenuItem(monitor.FriendlyName);
            monitorMenu.DropDownItems.Add("Enable device", null, async (_, _) => await _display.EnableMonitorAsync(monitor.DeviceInstanceId));
            monitorMenu.DropDownItems.Add("Disable device", null, async (_, _) => await _display.DisableMonitorAsync(monitor.DeviceInstanceId));
            monitorsMenu.DropDownItems.Add(monitorMenu);
        }

        menu.Items.Add(monitorsMenu);

        var startup = new Forms.ToolStripMenuItem("Launch on startup")
        {
            Checked = _startup.IsEnabled(),
            CheckOnClick = true
        };
        startup.CheckedChanged += async (_, _) =>
        {
            _config.LaunchOnStartup = startup.Checked;
            _startup.SetEnabled(startup.Checked, _config.StartMinimized);
            await _configService.SaveAsync(_config);
        };
        menu.Items.Add(startup);

        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add("Exit", null, async (_, _) =>
        {
            if (_config.RestorePreviousOnExit)
            {
                await _profiles.TryRestorePreviousStateAsync();
            }

            Dispose();
            System.Windows.Application.Current.Shutdown();
        });

        _notifyIcon.ContextMenuStrip = menu;
    }

    public void ShowWindow()
    {
        _window.Show();
        _window.WindowState = WindowState.Normal;
        _window.Activate();
    }

    public void ShowNotification(string title, string message)
    {
        _notifyIcon.BalloonTipTitle = title;
        _notifyIcon.BalloonTipText = message;
        _notifyIcon.BalloonTipIcon = Forms.ToolTipIcon.Info;
        _notifyIcon.ShowBalloonTip(2500);
    }

    public void Dispose()
    {
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
    }
}
