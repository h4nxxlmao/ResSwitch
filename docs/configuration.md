# Configuration

ResSwitch stores user settings in JSON:

```text
%APPDATA%\ResSwitch\config.json
```

The file is created automatically on first run.

## Top-Level Shape

```json
{
  "Profiles": [],
  "GameBindings": [],
  "Hotkeys": [],
  "StartMinimized": true,
  "LaunchOnStartup": false,
  "RestorePreviousOnExit": true,
  "PreferredMonitorDeviceName": "",
  "LastProfileName": null
}
```

## Profiles

Profiles define a resolution and refresh rate.

```json
{
  "Name": "Native 144",
  "MonitorDeviceName": "",
  "Width": 1920,
  "Height": 1080,
  "RefreshRate": 144,
  "BitsPerPixel": 32,
  "Hotkey": "F9"
}
```

Leave `MonitorDeviceName` empty to use the primary active display.

## Watchlist Bindings

Watchlist entries apply a profile while a process is running.

```json
{
  "DisplayName": "VS Code",
  "ProcessName": "Code",
  "ProfileName": "Native 144",
  "IsEnabled": true
}
```

`ProcessName` should be the executable name without `.exe`.

## Hotkeys

```json
{
  "Gesture": "Ctrl+Alt+R",
  "Action": "OpenWindow",
  "Target": "Window"
}
```

Supported actions:

- `Profile`
- `DisplayMode`
- `OpenWindow`
- `SleepDisplays`
- `RestorePrevious`

For `Profile`, `Target` is the profile name. For `DisplayMode`, `Target` is one of:

- `Internal`
- `Extend`
- `Duplicate`
- `External`
