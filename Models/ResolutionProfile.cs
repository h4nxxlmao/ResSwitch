using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;

namespace ResSwitch.Models;

public partial class ResolutionProfile : ObservableObject
{
    [ObservableProperty]
    private string name = "Profile";

    [ObservableProperty]
    private string monitorDeviceName = string.Empty;

    [ObservableProperty]
    private int width = 1920;

    [ObservableProperty]
    private int height = 1080;

    [ObservableProperty]
    private int refreshRate = 144;

    [ObservableProperty]
    private int bitsPerPixel = 32;

    [ObservableProperty]
    private string? hotkey;

    [JsonIgnore]
    public string Summary => $"{Width}x{Height} @ {RefreshRate} Hz";
}
