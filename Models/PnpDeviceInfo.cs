namespace ResSwitch.Models;

public sealed class PnpDeviceInfo
{
    public string InstanceId { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public string Location { get; init; } = string.Empty;

    public bool IsEnabled { get; init; }
}
