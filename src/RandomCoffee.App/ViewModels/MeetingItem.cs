using RandomCoffee.App.Services;
using RandomCoffee.Contracts;

namespace RandomCoffee.App.ViewModels;

public record MeetingItem(
    Guid Id,
    string Initials,
    string Partner,
    string PartnerInfo,
    string Place,
    string When,
    string Contacts,
    bool HasContacts,
    string ShareStatus,
    bool CanShare)
{
    public bool HasShareStatus => ShareStatus.Length > 0;

    public static MeetingItem From(MeetingDto m)
    {
        var happened = m.MeetAt is { } at && at <= DateTimeOffset.Now;
        var contacts = string.Join("   ", new[]
        {
            m.Partner.Vk is { } vk ? $"ВК: {vk}" : null,
            m.Partner.Telegram is { } tg ? $"Telegram: {tg}" : null,
        }.Where(c => c is not null));

        return new MeetingItem(
            m.Id,
            NameFormat.Initials(m.Partner.Name),
            m.Partner.Name,
            $"{m.Partner.Institute}, {m.Partner.Course} курс",
            m.Place.Name,
            m.MeetAt is { } meetAt
                ? $"{meetAt.ToLocalTime():dd.MM.yyyy · HH:mm}"
                : $"{m.CreatedAt.ToLocalTime():dd.MM.yyyy} · не подтверждена",
            contacts,
            contacts.Length > 0,
            m.ISharedContacts ? "Вы поделились своими контактами" : "",
            happened && !m.ISharedContacts);
    }
}
