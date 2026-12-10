using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RandomCoffee.App.Services;
using RandomCoffee.Contracts;

namespace RandomCoffee.App.ViewModels;

public enum SearchState { NoProfile, Idle, Waiting, Found }

public partial class SearchViewModel(ApiClient api, AlertService alerts) : PageViewModel
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(3);

    public MinuteOption[] MinuteOptions { get; } = [new(1, column: 0), new(5, column: 1), new(10, column: 2)];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNoProfile), nameof(IsIdle), nameof(IsWaiting), nameof(IsFound))]
    public partial SearchState State { get; set; } = SearchState.Idle;

    public bool IsNoProfile => State == SearchState.NoProfile;
    public bool IsIdle => State == SearchState.Idle;
    public bool IsWaiting => State == SearchState.Waiting;
    public bool IsFound => State == SearchState.Found;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PartnerInitials), nameof(PartnerName), nameof(PartnerInfo), nameof(PartnerFirstName),
        nameof(PartnerHobbies), nameof(PlaceName), nameof(PlaceDescription), nameof(MyStatus), nameof(PartnerStatus), nameof(HasMeetTime), nameof(MeetTime),
        nameof(IsConfirmed), nameof(ShowConfirmControls), nameof(CanSearchAgain))]
    [NotifyCanExecuteChangedFor(nameof(GoCommand), nameof(SelectMinutesCommand))]
    public partial MeetingDto? Meeting { get; set; }

    public string PartnerInitials => Meeting is null ? "" : NameFormat.Initials(Meeting.Partner.Name);

    public string PartnerName => Meeting?.Partner.Name ?? "";

    public List<string> PartnerHobbies => Meeting?.Partner.Hobbies ?? [];

    public string PartnerInfo => Meeting is null ? "" : $"{Meeting.Partner.Institute}, {Meeting.Partner.Course} курс";

    public string PartnerFirstName => Meeting is null ? "" : NameFormat.FirstName(Meeting.Partner.Name);

    public string PlaceName => Meeting?.Place.Name ?? "";

    public string PlaceDescription => Meeting is null ? "" : $"{Meeting.Place.Description}. {Meeting.Place.Hint}.";

    public string MyStatus =>
        Meeting?.MyArriveAt is { } mine ? $"иду, буду в {mine.ToLocalTime():HH:mm}" : "ещё не подтвердили";

    public string PartnerStatus =>
        Meeting?.PartnerArriveAt is { } theirs ? $"идёт, будет в {theirs.ToLocalTime():HH:mm}" : "ещё не подтвердил(а)";

    public bool HasMeetTime => Meeting?.MeetAt is not null;

    public string MeetTime => Meeting?.MeetAt is { } at ? $"{at.ToLocalTime():HH:mm}" : "";

    public bool IsConfirmed => Meeting?.MyArriveAt is not null;

    public bool ShowConfirmControls => !IsConfirmed;

    public bool CanSearchAgain => !IsConfirmed || Meeting?.MeetAt is { } at && at <= DateTimeOffset.Now;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(GoCommand))]
    public partial int? ChosenMinutes { get; set; }

    partial void OnChosenMinutesChanged(int? value)
    {
        foreach (var option in MinuteOptions)
            option.IsSelected = option.Minutes == value;
    }

    partial void OnMeetingChanged(MeetingDto? oldValue, MeetingDto? newValue)
    {
        if (newValue is null)
            return;
        if (oldValue?.Id != newValue.Id)
            ChosenMinutes = null;

        State = SearchState.Found;

        if (newValue.MeetAt is { } meetAt && meetAt <= DateTimeOffset.Now)
            StopPolling();
        else
            StartPolling();
    }

    public async Task OnAppearingAsync()
    {
        if (!PollCommand.IsRunning && Meeting is null)
            await RestoreAsync();
    }

    private async Task RestoreAsync()
    {
        if (!LocalUser.HasProfile)
        {
            State = SearchState.NoProfile;
            return;
        }

        try
        {
            IsNoNetwork = false;
            ApplySearch(await api.GetSearchStatusAsync(LocalUser.ProfileId));
        }
        catch (NoUrfuNetworkException)
        {
            IsNoNetwork = true;
        }
    }

    [RelayCommand]
    private async Task StartAsync()
    {
        try
        {
            ApplySearch(await api.StartSearchAsync(LocalUser.ProfileId));
        }
        catch (NoUrfuNetworkException)
        {
            IsNoNetwork = true;
        }
        catch (InvalidOperationException ex)
        {
            await alerts.ShowAsync("Поиск", ex.Message);
        }
    }

    [RelayCommand]
    private async Task CancelSearchAsync()
    {
        StopPolling();
        State = SearchState.Idle;
        try
        {
            await api.CancelSearchAsync(LocalUser.ProfileId);
        }
        catch (NoUrfuNetworkException)
        {
            IsNoNetwork = true;
        }
    }

    [RelayCommand(CanExecute = nameof(CanSelectMinutes))]
    private void SelectMinutes(MinuteOption option) => ChosenMinutes = option.Minutes;

    private bool CanSelectMinutes(MinuteOption? option) => Meeting is not null && !IsConfirmed;

    [RelayCommand(CanExecute = nameof(CanGo))]
    private async Task GoAsync()
    {
        try
        {
            Meeting = await api.ConfirmMeetingAsync(Meeting!.Id, LocalUser.ProfileId, ChosenMinutes!.Value);
        }
        catch (NoUrfuNetworkException)
        {
            IsNoNetwork = true;
        }
    }

    private bool CanGo() => Meeting is not null && ChosenMinutes is not null;

    [RelayCommand]
    private void NewSearch()
    {
        StopPolling();
        Meeting = null;
        ChosenMinutes = null;
        State = SearchState.Idle;
    }

    [RelayCommand]
    private Task GoToProfileAsync() => Shell.Current.GoToAsync("//profile");

    protected override async Task OnRetryAsync()
    {
        if (Meeting is null)
            await RestoreAsync();
        else
            IsNoNetwork = false;
    }

    private void ApplySearch(SearchStatusDto? status)
    {
        if (status is null)
        {
            StopPolling();
            State = SearchState.Idle;
        }
        else if (status.Meeting is { } meeting)
        {
            Meeting = meeting;
        }
        else
        {
            State = SearchState.Waiting;
            StartPolling();
        }
    }

    private void StartPolling()
    {
        if (!PollCommand.IsRunning)
            PollCommand.Execute(null);
    }

    private void StopPolling() => PollCommand.Cancel();

    [RelayCommand]
    private async Task PollAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(PollInterval);
        try
        {
            while (await timer.WaitForNextTickAsync(ct))
            {
                try
                {
                    if (Meeting is { } meeting)
                    {
                        var updated = await api.GetMeetingAsync(meeting.Id, LocalUser.ProfileId);
                        if (!ct.IsCancellationRequested)
                            Meeting = updated;
                    }
                    else
                    {
                        var status = await api.GetSearchStatusAsync(LocalUser.ProfileId);
                        if (!ct.IsCancellationRequested)
                            ApplySearch(status);
                    }
                }
                catch (NoUrfuNetworkException)
                {
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
    }
}
