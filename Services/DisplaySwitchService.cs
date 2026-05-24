using System.Diagnostics;
using ResSwitch.Models;

namespace ResSwitch.Services;

public sealed class DisplaySwitchService
{
    private readonly LogService _log;

    public DisplaySwitchService(LogService log)
    {
        _log = log;
    }

    public async Task SwitchAsync(DisplaySwitchMode mode)
    {
        var argument = mode switch
        {
            DisplaySwitchMode.Internal => "/internal",
            DisplaySwitchMode.Extend => "/extend",
            DisplaySwitchMode.Duplicate => "/clone",
            DisplaySwitchMode.External => "/external",
            _ => "/extend"
        };

        Process.Start(new ProcessStartInfo
        {
            FileName = "DisplaySwitch.exe",
            Arguments = argument,
            UseShellExecute = true,
            WindowStyle = ProcessWindowStyle.Hidden
        });

        await _log.WriteAsync("Display mode switched", mode.ToString());
    }
}
