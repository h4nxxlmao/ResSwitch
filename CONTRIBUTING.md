# Contributing

Thanks for taking a look at ResSwitch.

## Setup

Install the .NET 8 SDK, then build:

```powershell
dotnet restore
dotnet build
```

## Guidelines

- Keep the app small and predictable.
- Prefer built-in Windows APIs and tools over extra dependencies.
- Keep UI changes close to standard Windows desktop conventions.
- Avoid surprising display changes during tests.
- Do not commit local config, logs, `bin/`, `obj/`, or `.vs/`.

## Pull Requests

Please include:

- What changed
- Why it changed
- How it was tested
- Any Windows permission or UAC behavior affected by the change

## Safety

Display and PnP device changes can disrupt the active desktop session. Test carefully and document behavior clearly.
