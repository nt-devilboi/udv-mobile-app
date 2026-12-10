using Microsoft.EntityFrameworkCore;
using RandomCoffee.Api.Data;
using RandomCoffee.Api.Services;
using RandomCoffee.Contracts;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Db")));
builder.Services.AddScoped<MatchService>();

var app = builder.Build();

// Учебный проект: схема создаётся сама при первом запуске, без миграций.
using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();

app.UseMiddleware<UrfuNetworkMiddleware>();

var api = app.MapGroup("/api");

// Приложение дёргает этот адрес, чтобы понять, есть ли сеть УрФУ.
api.MapGet("/health", () => Results.Ok("ok"));

api.MapGet("/profiles/{id:guid}", async (Guid id, AppDbContext db) =>
    await db.Profiles.FindAsync(id) is { } p ? Results.Ok(ProfileMapping.ToDto(p, withContacts: true)) : Results.NotFound());

api.MapPut("/profiles/{id:guid}", async (Guid id, ProfileDto dto, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Institute) || dto.Course is < 1 or > 6)
        return Results.BadRequest("Заполните ФИО, институт и курс (1–6)");

    var p = await db.Profiles.FindAsync(id);
    if (p is null)
        db.Profiles.Add(p = new Profile { Id = id });
    p.Name = dto.Name.Trim();
    p.Institute = dto.Institute.Trim();
    p.Course = dto.Course;
    p.Hobbies = (dto.Hobbies ?? [])
        .Select(h => h.Trim())
        .Where(h => h.Length is > 0 and <= 30)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .Take(15)
        .ToList();
    p.Vk = string.IsNullOrWhiteSpace(dto.Vk) ? null : dto.Vk.Trim();
    p.Telegram = string.IsNullOrWhiteSpace(dto.Telegram) ? null : dto.Telegram.Trim();
    await db.SaveChangesAsync();
    return Results.Ok(ProfileMapping.ToDto(p, withContacts: true));
});

api.MapGet("/places", async (AppDbContext db) =>
    await db.Places.Select(p => new PlaceDto(p.Id, p.Name, p.Description, p.Hint)).ToListAsync());

api.MapPost("/search", async (SearchRequestDto req, MatchService match, AppDbContext db) =>
{
    if (await db.Profiles.FindAsync(req.ProfileId) is null)
        return Results.BadRequest("Сначала заполните анкету");
    return Results.Ok(await match.StartAsync(req.ProfileId));
});

api.MapGet("/search/{profileId:guid}", async (Guid profileId, MatchService match) =>
    await match.GetStatusAsync(profileId) is { } status ? Results.Ok(status) : Results.NotFound());

api.MapDelete("/search/{profileId:guid}", async (Guid profileId, MatchService match) =>
{
    await match.CancelAsync(profileId);
    return Results.NoContent();
});

api.MapGet("/meetings/{profileId:guid}", (Guid profileId, MatchService match) => match.GetMeetingsAsync(profileId));

// Одна встреча: приложение опрашивает её, пока собеседник не подтвердит.
api.MapGet("/meetings/{meetingId:guid}/for/{profileId:guid}", async (Guid meetingId, Guid profileId, MatchService match) =>
    await match.FindMeetingAsync(meetingId, profileId) is { } m ? Results.Ok(m) : Results.NotFound());

api.MapPost("/meetings/{meetingId:guid}/confirm", async (Guid meetingId, ConfirmRequestDto req, MatchService match) =>
{
    if (!MatchService.AllowedMinutes.Contains(req.ArriveInMinutes))
        return Results.BadRequest("Можно выбрать 1, 5 или 10 минут");
    return await match.ConfirmAsync(meetingId, req.ProfileId, req.ArriveInMinutes) is { } m ? Results.Ok(m) : Results.NotFound();
});

// «Встреча состоялась, поделиться контактами». Только после времени встречи.
api.MapPost("/meetings/{meetingId:guid}/share-contacts", async (Guid meetingId, ProfileActionDto req, MatchService match) =>
    await match.ShareContactsAsync(meetingId, req.ProfileId) switch
    {
        null => Results.NotFound(),
        { ISharedContacts: false } => Results.BadRequest("Поделиться контактами можно после встречи"),
        var m => Results.Ok(m),
    });

app.Run();
