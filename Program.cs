using Microsoft.EntityFrameworkCore;
using wt_lab7_7postgres_efcore_mamedova.Data;
using wt_lab7_7postgres_efcore_mamedova.Models;


AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
var builder = WebApplication.CreateBuilder(args);

// 1. Настройка подключения к БД (для Render и локально)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");

if (!string.IsNullOrWhiteSpace(databaseUrl))
{
    var uri = new Uri(databaseUrl);
    
    // Безопасно разбиваем логин и пароль
    var userInfo = uri.UserInfo.Split(':', 2);
    var username = userInfo.Length > 0 ? Uri.UnescapeDataString(userInfo[0]) : "";
    var password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : "";
    
    // Переименовали port в dbPort, чтобы не было конфликта
    var dbPort = uri.Port > 0 ? uri.Port : 5432; 
    var database = uri.AbsolutePath.TrimStart('/');
    var host = uri.Host;

    connectionString = $"Host={host};Port={dbPort};Database={database};Username={username};Password={password};SSL Mode=Disable";
}

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

var app = builder.Build();

// Автоматическое применение миграций при запуске (пункт 12)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// --- CRUD ОПЕРАЦИИ ---

// Получение списка всех номеров
app.MapGet("/api/rooms", async (AppDbContext db) => 
    await db.Rooms.ToListAsync());

// Получение по ID
app.MapGet("/api/rooms/{id}", async (int id, AppDbContext db) =>
{
    var room = await db.Rooms.FirstOrDefaultAsync(x => x.Id == id);
    return room == null ? Results.NotFound() : Results.Ok(room);
});

// Поиск по названию (пункт 15)
app.MapGet("/api/rooms/search", async (string? search, AppDbContext db) =>
{
    var query = db.Rooms.AsQueryable();
    if (!string.IsNullOrWhiteSpace(search))
        query = query.Where(x => x.Name.ToLower().Contains(search.ToLower()));
    
    return Results.Ok(await query.ToListAsync());
});

// Добавление (Create)
app.MapPost("/api/rooms", async (Room room, AppDbContext db) =>
{
    room.CreatedAt = DateTime.UtcNow; // Ставим текущую дату
    db.Rooms.Add(room);
    await db.SaveChangesAsync();
    return Results.Created($"/api/rooms/{room.Id}", room);
});

// Изменение (Update)
app.MapPut("/api/rooms/{id}", async (int id, Room updatedRoom, AppDbContext db) =>
{
    var room = await db.Rooms.FirstOrDefaultAsync(x => x.Id == id);
    if (room == null) return Results.NotFound();

    room.Name = updatedRoom.Name;
    room.Category = updatedRoom.Category;
    room.PricePerNight = updatedRoom.PricePerNight;
    room.IsAvailable = updatedRoom.IsAvailable;

    await db.SaveChangesAsync();
    return Results.Ok(room);
});

// Удаление (Delete)
app.MapDelete("/api/rooms/{id}", async (int id, AppDbContext db) =>
{
    var room = await db.Rooms.FirstOrDefaultAsync(x => x.Id == id);
    if (room == null) return Results.NotFound();

    db.Rooms.Remove(room);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// --- LINQ ЗАПРОСЫ (пункт 19) ---

// 1. Фильтрация по цене (номера дороже 3000)
app.MapGet("/api/rooms/filter/expensive", async (AppDbContext db) =>
    await db.Rooms.Where(x => x.PricePerNight > 3000).ToListAsync());

// 2. Сортировка по цене (от дешевых к дорогим)
app.MapGet("/api/rooms/sort/price", async (AppDbContext db) =>
    await db.Rooms.OrderBy(x => x.PricePerNight).ToListAsync());

// 3. Свободные номера (сортировка по названию)
app.MapGet("/api/rooms/available", async (AppDbContext db) =>
    await db.Rooms.Where(x => x.IsAvailable).OrderBy(x => x.Name).ToListAsync());

// Настройка порта для Render
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
app.Run($"http://0.0.0.0:{port}");