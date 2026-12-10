using Microsoft.EntityFrameworkCore;
using RandomCoffee.Api.Data;
using RandomCoffee.Api.Services;
using RandomCoffee.Contracts;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Db")));

var app = builder.Build();

// Учебный проект: схема создаётся сама при первом запуске, без миграций.
using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();

var api = app.MapGroup("/api");

// Проверка, что сервер доступен.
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

app.Run();
