using RandomCoffee.Api.Data;
using RandomCoffee.Contracts;

namespace RandomCoffee.Api.Services;

/// <summary>Анкета в DTO. Контакты (ВК, Telegram) отдаём, только если владелец ими поделился.</summary>
public static class ProfileMapping
{
    public static ProfileDto ToDto(Profile p, bool withContacts) =>
        new(p.Id, p.Name, p.Institute, p.Course, p.Hobbies,
            withContacts ? p.Vk : null,
            withContacts ? p.Telegram : null);
}
