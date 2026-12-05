namespace wt_lab8_8razor_postgresql_mamedova.Models;

public class Room
{
    public int Id { get; set; }
    public string Name { get; set; } = "";          // Номер (например, "101")
    public string Category { get; set; } = "";      // Категория (Стандарт, Люкс)
    public decimal PricePerNight { get; set; }      // Цена за ночь
    public bool IsAvailable { get; set; }           // Доступен ли
    public string Description { get; set; } = "";   // Описание (добавим для 8-й лабы)
}