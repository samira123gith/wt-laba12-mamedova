namespace wt_lab7_7postgres_efcore_mamedova.Models;

public class Room
{
    public int Id { get; set; }
    public string Name { get; set; } = "";          // Название/номер номера
    public string Category { get; set; } = "";      // Категория (Люкс, Стандарт)
    public decimal PricePerNight { get; set; }      // Цена за ночь
    public bool IsAvailable { get; set; }           // Свободен ли
    public DateTime CreatedAt { get; set; }         // Добавлено для WT-7
}