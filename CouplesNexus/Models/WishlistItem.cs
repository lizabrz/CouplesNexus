using System.ComponentModel.DataAnnotations;

namespace CouplesNexus.Models
{
    public enum DesireLevel
    {
        Low = 1,    // Ну такое
        Medium = 2, // Хотелось бы
        High = 3,   // Очень хочу
        Extreme = 4 // Мечта жизни
    }

    public class WishlistItem
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;

        [Required] public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = "Разное"; // Одежда, Техника, Игры...
        public string? Link { get; set; } // Ссылка на магазин
        public decimal? Price { get; set; }

        public DesireLevel Desire { get; set; } = DesireLevel.Medium;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}