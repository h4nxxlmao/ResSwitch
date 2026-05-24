using Newtonsoft.Json;
using ResSwitch.Models;

namespace ResSwitch.Services;

public sealed class ConfigService
{
    private static readonly JsonSerializerSettings SerializerSettings = new()
    {
        Formatting = Formatting.Indented,
        TypeNameHandling = TypeNameHandling.None
    };

    public string ConfigDirectory { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "ResSwitch");

    public string ConfigPath => Path.Combine(ConfigDirectory, "config.json");

    public async Task<AppConfig> LoadAsync()
    {
        Directory.CreateDirectory(ConfigDirectory);

        if (!File.Exists(ConfigPath))
        {
            var created = AppConfig.CreateDefault();
            await SaveAsync(created);
            return created;
        }

        var json = await File.ReadAllTextAsync(ConfigPath);
        var config = JsonConvert.DeserializeObject<AppConfig>(json, SerializerSettings) ?? AppConfig.CreateDefault();
        if (ApplyMigrations(config))
        {
            await SaveAsync(config);
        }

        return config;
    }

    public async Task SaveAsync(AppConfig config)
    {
        Directory.CreateDirectory(ConfigDirectory);
        var json = JsonConvert.SerializeObject(config, SerializerSettings);
        await File.WriteAllTextAsync(ConfigPath, json);
    }

    private static bool ApplyMigrations(AppConfig config)
    {
        var changed = RemoveOldDefault120HzProfile(config);

        foreach (var binding in DefaultAppBindings())
        {
            changed |= AddDefaultBinding(config, binding);
        }

        foreach (var hotkey in DefaultHotkeys())
        {
            changed |= AddDefaultHotkey(config, hotkey);
        }

        return changed;
    }

    private static bool RemoveOldDefault120HzProfile(AppConfig config)
    {
        var removed = config.Profiles.RemoveAll(profile =>
            profile.Name.Equals("Performance 120", StringComparison.OrdinalIgnoreCase)
            || profile is { Width: 1600, Height: 900, RefreshRate: 120 }) > 0;

        if (removed && config.LastProfileName?.Equals("Performance 120", StringComparison.OrdinalIgnoreCase) == true)
        {
            config.LastProfileName = null;
        }

        return removed;
    }

    private static IEnumerable<GameBinding> DefaultAppBindings()
    {
        yield return new GameBinding
        {
            DisplayName = "Visual Studio",
            ProcessName = "devenv",
            ProfileName = "Native 144",
            IsEnabled = true
        };

        yield return new GameBinding
        {
            DisplayName = "VS Code",
            ProcessName = "Code",
            ProfileName = "Native 144",
            IsEnabled = true
        };
    }

    private static bool AddDefaultBinding(AppConfig config, GameBinding defaultBinding)
    {
        var exists = config.GameBindings.Any(binding =>
            binding.ProcessName.Equals(defaultBinding.ProcessName, StringComparison.OrdinalIgnoreCase)
            || binding.DisplayName.Equals(defaultBinding.DisplayName, StringComparison.OrdinalIgnoreCase));

        if (exists)
        {
            return false;
        }

        config.GameBindings.Add(defaultBinding);

        return true;
    }

    private static IEnumerable<HotkeyBinding> DefaultHotkeys()
    {
        yield return new HotkeyBinding { Gesture = "Ctrl+Alt+R", Action = HotkeyAction.OpenWindow, Target = "Window" };
        yield return new HotkeyBinding { Gesture = "Ctrl+Alt+S", Action = HotkeyAction.SleepDisplays, Target = "Displays" };
        yield return new HotkeyBinding { Gesture = "Ctrl+Alt+B", Action = HotkeyAction.RestorePrevious, Target = "Previous" };
        yield return new HotkeyBinding { Gesture = "Ctrl+Alt+1", Action = HotkeyAction.DisplayMode, Target = "Internal" };
    }

    private static bool AddDefaultHotkey(AppConfig config, HotkeyBinding hotkey)
    {
        var exists = config.Hotkeys.Any(existing =>
            existing.Gesture.Equals(hotkey.Gesture, StringComparison.OrdinalIgnoreCase)
            || existing.Action == hotkey.Action && existing.Target.Equals(hotkey.Target, StringComparison.OrdinalIgnoreCase));

        if (exists)
        {
            return false;
        }

        config.Hotkeys.Add(hotkey);
        return true;
    }
}
