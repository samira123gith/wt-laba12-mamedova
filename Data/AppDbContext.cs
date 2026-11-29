using Microsoft.EntityFrameworkCore;
using wt_lab7_7postgres_efcore_mamedova.Models;

namespace wt_lab7_7postgres_efcore_mamedova.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Room> Rooms => Set<Room>();

    // Начальные данные (пункт 23 методички)
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Room>().HasData(
            new Room { Id = 1, Name = "101", Category = "Стандарт", PricePerNight = 2500, IsAvailable = true, CreatedAt = new DateTime(2026, 1, 1) },
            new Room { Id = 2, Name = "Люкс-А", Category = "Люкс", PricePerNight = 8000, IsAvailable = true, CreatedAt = new DateTime(2026, 1, 2) }
        );
    }
}