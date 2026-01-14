using System.ComponentModel.DataAnnotations;

namespace CouplesNexus.Models
{
    public class DiaryEntry
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty; // Кто написал

        [Required(ErrorMessage = "Запись не может быть пустой")]
        public string Content { get; set; } = string.Empty; // Текст

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsPublic { get; set; } // true = видит партнер, false = только я (и AI)

        // Связь: у одной записи может быть много реакций
        public List<Reaction> Reactions { get; set; } = new List<Reaction>();
    }
}