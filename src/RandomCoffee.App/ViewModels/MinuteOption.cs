using CommunityToolkit.Mvvm.ComponentModel;

namespace RandomCoffee.App.ViewModels;

public partial class MinuteOption(int minutes, int column) : ObservableObject
{
    public int Minutes { get; } = minutes;

    public int Column { get; } = column;

    public string Text => $"{Minutes} мин";

    [ObservableProperty]
    public partial bool IsSelected { get; set; }
}
