namespace RandomCoffee.Api.Data;

public class Profile
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Institute { get; set; } = "";
    public int Course { get; set; }
    public List<string> Hobbies { get; set; } = [];
    public string? Vk { get; set; }
    public string? Telegram { get; set; }
}

public class Place
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Hint { get; set; } = "";
}

public class SearchEntry
{
    public Guid ProfileId { get; set; }
    public DateTimeOffset StartedAt { get; set; }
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
    public DateTimeOffset? FirstArriveAt { get; set; }
    public DateTimeOffset? SecondArriveAt { get; set; }
    public bool FirstSharedContacts { get; set; }
    public bool SecondSharedContacts { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
