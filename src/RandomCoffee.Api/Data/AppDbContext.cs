using Microsoft.EntityFrameworkCore;

namespace RandomCoffee.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<Place> Places => Set<Place>();
    public DbSet<SearchEntry> SearchQueue => Set<SearchEntry>();
    public DbSet<Meeting> Meetings => Set<Meeting>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<SearchEntry>().HasKey(x => x.ProfileId);

        b.Entity<Meeting>().HasOne(m => m.FirstProfile).WithMany().HasForeignKey(m => m.FirstProfileId);
        b.Entity<Meeting>().HasOne(m => m.SecondProfile).WithMany().HasForeignKey(m => m.SecondProfileId);

        // Места кампуса ИРИТ-РТФ (Новокольцовский).
        b.Entity<Place>().HasData(
            new Place { Id = 1, Name = "Столовая", Description = "Большая столовая кампуса на 600 мест", Hint = "У входа в столовую" },
            new Place { Id = 2, Name = "Атриум ИРИТ-РТФ", Description = "Центральное пространство корпуса ИРИТ-РТФ", Hint = "В центре атриума" },
            new Place { Id = 3, Name = "Пространство Яндекса", Description = "Пространство партнёра в корпусе ИРИТ-РТФ", Hint = "У входа в пространство" },
            new Place { Id = 4, Name = "Пространство Контура", Description = "Пространство партнёра в корпусе ИРИТ-РТФ", Hint = "У входа в пространство" });
    }
}
