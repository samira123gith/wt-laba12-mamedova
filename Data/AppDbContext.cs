using Microsoft.EntityFrameworkCore;
using wt_lab8_8razor_postgresql_mamedova.Models;

namespace wt_lab8_8razor_postgresql_mamedova.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<User> Users => Set<User>();
}