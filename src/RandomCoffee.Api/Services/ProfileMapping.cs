using RandomCoffee.Api.Data;
using RandomCoffee.Contracts;

namespace RandomCoffee.Api.Services;

public static class ProfileMapping
{
    public static ProfileDto ToDto(Profile p, bool withContacts) =>
        new(p.Id, p.Name, p.Institute, p.Course, p.Hobbies,
            withContacts ? p.Vk : null,
            withContacts ? p.Telegram : null);
}
