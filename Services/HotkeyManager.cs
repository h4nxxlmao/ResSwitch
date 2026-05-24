using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using ResSwitch.Models;

namespace ResSwitch.Services;

public sealed class HotkeyManager : IDisposable
{
    private const int WmHotkey = 0x0312;
    private readonly Dictionary<int, HotkeyBinding> _bindings = [];
    private readonly HashSet<string> _registeredGestures = new(StringComparer.OrdinalIgnoreCase);
    private HwndSource? _source;
    private int _currentId = 9000;

    public event EventHandler<HotkeyBinding>? HotkeyPressed;

    public void Attach(Window window, IEnumerable<HotkeyBinding> hotkeys)
    {
        var helper = new WindowInteropHelper(window);
        _source = HwndSource.FromHwnd(helper.Handle);
        _source?.AddHook(WndProc);

        foreach (var binding in hotkeys.Where(h => !string.IsNullOrWhiteSpace(h.Gesture)))
        {
            Register(binding, helper.Handle);
        }
    }

    public void Dispose()
    {
        if (_source is null)
        {
            return;
        }

        foreach (var id in _bindings.Keys)
        {
            UnregisterHotKey(_source.Handle, id);
        }

        _source.RemoveHook(WndProc);
        _bindings.Clear();
        _registeredGestures.Clear();
    }

    private void Register(HotkeyBinding binding, IntPtr handle)
    {
        if (!_registeredGestures.Add(binding.Gesture))
        {
            return;
        }

        if (!TryParseGesture(binding.Gesture, out var modifiers, out var key))
        {
            return;
        }

        var id = _currentId++;
        if (RegisterHotKey(handle, id, modifiers, key))
        {
            _bindings[id] = binding;
        }
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WmHotkey && _bindings.TryGetValue(wParam.ToInt32(), out var binding))
        {
            HotkeyPressed?.Invoke(this, binding);
            handled = true;
        }

        return IntPtr.Zero;
    }

    private static bool TryParseGesture(string gesture, out uint modifiers, out uint key)
    {
        modifiers = 0;
        key = 0;

        var parts = gesture.Split('+', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
        {
            return false;
        }

        foreach (var part in parts[..^1])
        {
            modifiers |= (uint)(part.ToUpperInvariant() switch
            {
                "ALT" => 0x0001,
                "CTRL" or "CONTROL" => 0x0002,
                "SHIFT" => 0x0004,
                "WIN" or "WINDOWS" => 0x0008,
                _ => 0
            });
        }

        var keyText = NormalizeKeyName(parts[^1]);
        if (!Enum.TryParse<Key>(keyText, true, out var parsedKey))
        {
            return false;
        }

        var keyEnum = KeyInterop.VirtualKeyFromKey(parsedKey);
        key = (uint)keyEnum;
        return key != 0;
    }

    private static string NormalizeKeyName(string key)
    {
        if (key.Length == 1 && char.IsDigit(key[0]))
        {
            return $"D{key}";
        }

        return key;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
}
