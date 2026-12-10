using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RandomCoffee.App.Services;

namespace RandomCoffee.App.ViewModels;

public abstract partial class PageViewModel : ObservableObject
{
    [ObservableProperty]
    public partial bool IsNoNetwork { get; set; }

    public bool CanShareApp => AppSharing.IsAvailable;

    [RelayCommand]
    private Task ShareAppAsync() => AppSharing.ShareApkAsync();

    [RelayCommand]
    private Task RetryAsync() => OnRetryAsync();

    protected abstract Task OnRetryAsync();
}
