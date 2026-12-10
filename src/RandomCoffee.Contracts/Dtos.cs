namespace RandomCoffee.Contracts;

public record ProfileDto(
    Guid Id,
    string Name,
    string Institute,
    int Course,
    List<string> Hobbies,
    string? Vk,
    string? Telegram);

public record ProfileActionDto(Guid ProfileId);

public record SearchRequestDto(Guid ProfileId);

public record ConfirmRequestDto(Guid ProfileId, int ArriveInMinutes);

public record SearchStatusDto(bool IsWaiting, MeetingDto? Meeting);

public record PlaceDto(int Id, string Name, string Description, string Hint);

public record MeetingDto(
    Guid Id,
    ProfileDto Partner,
    PlaceDto Place,
    DateTimeOffset? MyArriveAt,
    DateTimeOffset? PartnerArriveAt,
    DateTimeOffset? MeetAt,
    DateTimeOffset CreatedAt,
    bool ISharedContacts);
