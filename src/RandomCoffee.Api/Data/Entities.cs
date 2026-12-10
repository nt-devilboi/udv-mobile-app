namespace RandomCoffee.Api.Data;

public class Profile
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Institute { get; set; } = "";
    public int Course { get; set; }
    /// <summary>Теги хобби. В PostgreSQL хранится как text[].</summary>
    public List<string> Hobbies { get; set; } = [];
    public string? Vk { get; set; }
    public string? Telegram { get; set; }
}

/// <summary>Место на кампусе ИРИТ-РТФ, из которого случайно выбирается место встречи.</summary>
public class Place
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    /// <summary>Короткая подсказка, как дойти.</summary>
    public string Hint { get; set; } = "";
}

/// <summary>Студент, который сейчас нажал «Найти собеседника» и ждёт пару.</summary>
public class SearchEntry
{
    public Guid ProfileId { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    /// <summary>Заполняется, когда пару нашёл другой студент. Клиент заберёт встречу при следующем опросе.</summary>
    public Guid? MeetingId { get; set; }
}

public class Meeting
{
    public Guid Id { get; set; }
    public Guid FirstProfileId { get; set; }
    public Profile FirstProfile { get; set; } = null!;
    public Guid SecondProfileId { get; set; }
    public Profile SecondProfile { get; set; } = null!;
    public int PlaceId { get; set; }
    public Place Place { get; set; } = null!;
    /// <summary>Когда первый обещал быть на месте. null — ещё не подтвердил.</summary>
    public DateTimeOffset? FirstArriveAt { get; set; }
    public DateTimeOffset? SecondArriveAt { get; set; }
    /// <summary>Первый после встречи разрешил показать второму свои контакты.</summary>
    public bool FirstSharedContacts { get; set; }
    public bool SecondSharedContacts { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
