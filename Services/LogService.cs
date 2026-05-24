namespace ResSwitch.Services;

public sealed class LogService
{
    private readonly string _path;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public LogService(ConfigService config)
    {
        _path = Path.Combine(config.ConfigDirectory, "reswitch.log");
    }

    public async Task WriteAsync(string message, string? detail = null)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        var line = $"[{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss}] {message}";
        if (!string.IsNullOrWhiteSpace(detail))
        {
            line += $" | {detail}";
        }

        await _lock.WaitAsync();
        try
        {
            await File.AppendAllLinesAsync(_path, [line]);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<IReadOnlyList<string>> ReadRecentAsync(int take = 80)
    {
        if (!File.Exists(_path))
        {
            return [];
        }

        var lines = await File.ReadAllLinesAsync(_path);
        return lines.Reverse().Take(take).Reverse().ToArray();
    }
}
