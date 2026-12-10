using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RandomCoffee.App.Services;

namespace RandomCoffee.App.ViewModels;

public partial class MeetingsViewModel(ApiClient api, AlertService alerts) : PageViewModel
{
    [ObservableProperty]
    public partial IReadOnlyList<MeetingItem> Meetings { get; set; } = [];

    [ObservableProperty]
    public partial bool IsRefreshing { get; set; }

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            IsNoNetwork = false;
            var meetings = await api.GetMeetingsAsync(LocalUser.ProfileId);
            Meetings = meetings.Select(MeetingItem.From).ToList();
        }
        catch (NoUrfuNetworkException)
        {
            IsNoNetwork = true;
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    [RelayCommand]
    private async Task ShareContactsAsync(MeetingItem item)
    {
        try
        {
            await api.ShareContactsAsync(item.Id, LocalUser.ProfileId);
            await LoadAsync();
        }
        catch (NoUrfuNetworkException)
        {
            IsNoNetwork = true;
        }
        catch (InvalidOperationException ex)
        {
            await alerts.ShowAsync("Контакты", ex.Message);
        }
    }

    protected override Task OnRetryAsync() => LoadAsync();
}
