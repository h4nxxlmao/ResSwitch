# Security Policy

ResSwitch controls display settings and can request elevation for monitor device enable/disable. Treat changes in this area carefully.

## Reporting Issues

Please open a GitHub issue with:

- A clear description of the problem
- Windows version
- ResSwitch version or commit
- Relevant log lines from `%APPDATA%\ResSwitch\reswitch.log`

Do not include secrets or private machine identifiers unless they are needed and you are comfortable sharing them publicly.

## Scope

Security-sensitive areas include:

- Elevated PowerShell or `pnputil` commands
- Startup registration
- Global hotkeys
- Config parsing
- Device instance ID handling
