using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace RandomCoffee.App.ViewModels;

public partial class HobbyChip(string name) : ObservableObject
{
    public string Name { get; } = name;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Text))]
    public partial bool IsSelected { get; set; }

    public string Text => IsSelected ? $"✓ {Name}" : Name;

    [RelayCommand]
    private void Toggle() => IsSelected = !IsSelected;
}
