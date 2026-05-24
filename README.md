# ResSwitch

ResSwitch is a small Windows tray utility for switching display profiles, display modes, and monitor device state without opening Windows Settings every time.

It is built with C#, WPF, and .NET 8. The app is intentionally plain: a normal Windows utility window, a tray menu, JSON config, and global hotkeys.

## Features

- Save and switch resolution profiles, such as `1920x1080 @ 144 Hz`.
- Switch refresh rates with the Windows display API.
- Use Windows display modes: built-in only, extend, duplicate, external only.
- Turn screens off from the tray or hotkey.
- Enable or disable monitor devices with Windows PnP commands.
- Watch for apps like Valorant, Roblox, Visual Studio, and VS Code.
- Apply a profile while a watched app is running, then restore the previous state.
- Start minimized in the tray.
- Launch with Windows using the current-user Run key.
- Store config in readable JSON.
- Keep simple logs for display changes and detections.

## Screens

The app uses a standard Windows tabbed layout:

- **Profiles**: saved resolution and refresh-rate presets.
- **Displays**: display modes, sleep screens, monitor device enable/disable.
- **Watchlist**: apps that trigger profiles while running.
- **Startup**: background launch and global hotkeys.
- **Logs**: recent activity.

## Requirements

- Windows 10 or Windows 11
- .NET 8 Desktop Runtime, or the .NET 8 SDK for building
- Administrator permission for monitor device enable/disable

## Build

```powershell
dotnet restore
dotnet build
```

Run the debug build:

```powershell
.\bin\Debug\net8.0-windows\ResSwitch.exe
```

Publish a portable folder:

```powershell
dotnet publish -c Release -r win-x64 --self-contained false -o publish
```

## Default Hotkeys

| Hotkey | Action |
| --- | --- |
| `F9` | Switch to Native 144 |
| `F10` | Switch to Stretched 144 |
| `Ctrl+Alt+R` | Open ResSwitch |
| `Ctrl+Alt+S` | Sleep screens |
| `Ctrl+Alt+B` | Restore previous display state |
| `Ctrl+Alt+1` | Built-in display only |

Hotkeys are de-duplicated before registration so duplicate config entries do not overlap inside the app.

## Config

Config is stored at:

```text
%APPDATA%\ResSwitch\config.json
```

Logs are stored at:

```text
%APPDATA%\ResSwitch\reswitch.log
```

See [docs/configuration.md](docs/configuration.md) for the JSON shape.

## Monitor Device Enable/Disable

Device Manager-style monitor enable/disable requires elevation. ResSwitch runs elevated Windows device commands for this path:

- `Enable-PnpDevice`
- `Disable-PnpDevice`

Windows should show a UAC prompt. If the prompt is cancelled or the device is blocked by policy, the action will not complete.

See [docs/device-management.md](docs/device-management.md) for details.

## Open Source

ResSwitch is open source under the [MIT License](LICENSE).

Contributions are welcome. Please read [CONTRIBUTING.md](CONTRIBUTING.md) before opening larger changes.
