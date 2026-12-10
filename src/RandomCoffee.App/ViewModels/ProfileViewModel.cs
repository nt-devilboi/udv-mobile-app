using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RandomCoffee.App.Services;
using RandomCoffee.Contracts;

namespace RandomCoffee.App.ViewModels;

public partial class ProfileViewModel(ApiClient api, AlertService alerts) : PageViewModel
{
    private static readonly string[] PresetHobbies =
    [
        "Настолки", "Видеоигры", "Спорт", "Бег", "Музыка", "Кино", "Сериалы", "Аниме",
        "Книги", "Программирование", "Путешествия", "Фотография", "Рисование", "Готовка", "Танцы",
    ];

    private bool _loaded;

    public string[] Institutes { get; } =
    [
        "ИРИТ-РТФ", "ИЕНиМ", "ИнЭУ", "ИММт", "ИНМТ", "ИСА", "ИФКСиМП",
        "УГИ", "УралЭНИН", "ФТИ", "ХТИ", "Другой",
    ];

    public List<string> Courses { get; } = Enumerable.Range(1, 6).Select(c => $"{c} курс").ToList();

    public ObservableCollection<HobbyChip> Hobbies { get; } = new(PresetHobbies.Select(h => new HobbyChip(h)));

    [ObservableProperty]
    public partial string? Name { get; set; }

    [ObservableProperty]
    public partial string? Institute { get; set; }

    [ObservableProperty]
    public partial int CourseIndex { get; set; } = -1;

    [ObservableProperty]
    public partial string? NewHobby { get; set; }

    [ObservableProperty]
    public partial string? Vk { get; set; }

    [ObservableProperty]
    public partial string? Telegram { get; set; }

    public async Task OnAppearingAsync()
    {
        if (!_loaded)
            await LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            IsNoNetwork = false;
            var profile = await api.GetProfileAsync(LocalUser.ProfileId);
            if (profile is not null)
            {
                Name = profile.Name;
                Institute = Institutes.Contains(profile.Institute) ? profile.Institute : "Другой";
                CourseIndex = profile.Course - 1;
                foreach (var hobby in profile.Hobbies)
                    AddHobby(hobby);
                Vk = profile.Vk;
                Telegram = profile.Telegram;
            }
            LocalUser.HasProfile = profile is not null;
            _loaded = true;
        }
        catch (NoUrfuNetworkException)
        {
            IsNoNetwork = true;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name) || Institute is null || CourseIndex < 0)
        {
            await alerts.ShowAsync("Анкета", "Заполните ФИО, институт и курс.");
            return;
        }

        var profile = new ProfileDto(
            LocalUser.ProfileId,
            Name.Trim(),
            Institute,
            CourseIndex + 1,
            Hobbies.Where(h => h.IsSelected).Select(h => h.Name).ToList(),
            Vk?.Trim(),
            Telegram?.Trim());

        try
        {
            await api.SaveProfileAsync(profile);
            LocalUser.HasProfile = true;
            await alerts.ShowAsync("Анкета", "Сохранено. Можно искать собеседника!");
        }
        catch (NoUrfuNetworkException)
        {
            IsNoNetwork = true;
        }
        catch (InvalidOperationException ex)
        {
            await alerts.ShowAsync("Анкета", ex.Message);
        }
    }

    [RelayCommand]
    private void AddNewHobby()
    {
        var hobby = NewHobby?.Trim();
        if (string.IsNullOrEmpty(hobby))
            return;
        AddHobby(hobby);
        NewHobby = "";
    }

    private void AddHobby(string hobby)
    {
        var chip = Hobbies.FirstOrDefault(h => h.Name.Equals(hobby, StringComparison.OrdinalIgnoreCase));
        if (chip is null)
            Hobbies.Add(chip = new HobbyChip(hobby));
        chip.IsSelected = true;
    }

    protected override async Task OnRetryAsync()
    {
        if (_loaded)
            IsNoNetwork = false;
        else
            await LoadAsync();
    }
}
