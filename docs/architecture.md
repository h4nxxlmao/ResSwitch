# Architecture

ResSwitch is a WPF tray app using a small MVVM structure.

## Main Layers

- `Models/`: JSON config and display model types.
- `ViewModels/`: UI state and commands.
- `Services/`: Windows integration and app orchestration.
- `Interop/`: P/Invoke wrappers for display and SetupAPI calls.
- `Views/`: WPF templates used by the main tabbed window.

## Important Services

### `DisplayService`

Handles display enumeration, resolution switching, screen sleep, and monitor device operations.

### `PnpDeviceService`

Enumerates monitor PnP devices and runs elevated enable/disable commands.

### `GameMonitorService`

Polls the configured watchlist, applies profiles when a process appears, and restores the previous display state after the process exits.

### `HotkeyManager`

Registers global hotkeys with `RegisterHotKey` and routes them back into app actions.

### `TrayService`

Owns the system tray icon, context menu, and tray notifications.

### `ConfigService`

Loads, saves, and migrates `%APPDATA%\ResSwitch\config.json`.

## Design Notes

The UI intentionally uses standard WPF controls instead of custom styling. ResSwitch is meant to feel like a regular Windows utility that can sit quietly in the tray.
