using CommunityToolkit.Mvvm.ComponentModel;

namespace ResSwitch.Models;

public partial class GameBinding : ObservableObject
{
    [ObservableProperty]
    private string displayName = "Game";

    [ObservableProperty]
    private string processName = string.Empty;

    [ObservableProperty]
    private string profileName = string.Empty;

    [ObservableProperty]
    private bool isEnabled = true;
}
