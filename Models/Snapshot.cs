namespace ResSwitch.Models;

public sealed class DisplaySnapshot
{
    public string DeviceName { get; init; } = string.Empty;

    public int Width { get; init; }

    public int Height { get; init; }

    public int RefreshRate { get; init; }

    public int BitsPerPixel { get; init; } = 32;

    public ResolutionProfile ToProfile(string name)
    {
        return new ResolutionProfile
        {
            Name = name,
            MonitorDeviceName = DeviceName,
            Width = Width,
            Height = Height,
            RefreshRate = RefreshRate,
            BitsPerPixel = BitsPerPixel
        };
    }
}
