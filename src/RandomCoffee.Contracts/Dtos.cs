namespace RandomCoffee.Contracts;

/// <summary>
/// Анкета студента. Id генерирует приложение при первом запуске (входа через УрФУ нет).
/// Vk и Telegram необязательны. Собеседнику они приходят только после состоявшейся встречи,
/// если владелец сам решил ими поделиться, иначе null.
/// </summary>
public record ProfileDto(
    Guid Id,
    string Name, // ФИО одной строкой
    string Institute,
    int Course,
    List<string> Hobbies,
    string? Vk,
    string? Telegram);

/// <summary>Действие от имени студента (поделиться контактами и т.п.).</summary>
public record ProfileActionDto(Guid ProfileId);

/// <summary>Запрос «ищу собеседника».</summary>
public record SearchRequestDto(Guid ProfileId);

/// <summary>Подтверждение встречи: «буду на месте через N минут» (1, 5 или 10).</summary>
public record ConfirmRequestDto(Guid ProfileId, int ArriveInMinutes);

/// <summary>Ответ на поиск: либо ещё ждём, либо пара найдена и встреча создана.</summary>
public record SearchStatusDto(bool IsWaiting, MeetingDto? Meeting);

/// <summary>Место встречи на кампусе. Hint — как найти.</summary>
public record PlaceDto(int Id, string Name, string Description, string Hint);

/// <summary>
/// Встреча глазами конкретного студента: Partner — второй участник.
/// MyArriveAt / PartnerArriveAt — кто когда обещал быть (null — ещё не подтвердил).
/// MeetAt появляется, когда подтвердили оба: это более позднее из двух времён.
/// </summary>
public record MeetingDto(
    Guid Id,
    ProfileDto Partner,
    PlaceDto Place,
    DateTimeOffset? MyArriveAt,
    DateTimeOffset? PartnerArriveAt,
    DateTimeOffset? MeetAt,
    DateTimeOffset CreatedAt,
    bool ISharedContacts);
