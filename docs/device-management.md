# Device Management

ResSwitch has two different display-control paths. They are not the same thing.

## Display Mode

Display mode is the same family of behavior as `Win + P`.

ResSwitch uses:

```text
DisplaySwitch.exe
```

Supported modes:

- Built-in only
- Extend
- Duplicate
- External only

This path does not usually require administrator permission.

## Monitor Device Enable/Disable

Device enable/disable is the Device Manager-style path. This changes the PnP state of the monitor device, for example the state that can show as:

```text
This device is disabled. (Code 22)
```

ResSwitch uses elevated Windows device commands:

```powershell
Enable-PnpDevice -InstanceId "<monitor instance id>" -Confirm:$false
Disable-PnpDevice -InstanceId "<monitor instance id>" -Confirm:$false
```

If that fails, the app falls back to:

```powershell
pnputil.exe /enable-device "<monitor instance id>"
pnputil.exe /disable-device "<monitor instance id>"
```

This path requires administrator permission. Windows should show UAC.

## Troubleshooting

If enable/disable appears to do nothing:

- Make sure the UAC prompt was accepted.
- Check `%APPDATA%\ResSwitch\reswitch.log`.
- Confirm the monitor appears under Device Manager > Monitors.
- Try running ResSwitch as administrator.
- Some laptop panels and GPU-managed virtual monitors may not expose a normal monitor PnP state.
