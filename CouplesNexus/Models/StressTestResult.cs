using System.ComponentModel.DataAnnotations;

namespace CouplesNexus.Models
{
    public class StressTestResult
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public DateTime DateTaken { get; set; } = DateTime.UtcNow;

        // Шкала от 0 до 10 (насколько раздражает)
        public int Messiness { get; set; }      // Беспорядок
        public int Tardiness { get; set; }      // Опоздания
        public int Noise { get; set; }          // Шум
        public int Spending { get; set; }       // Траты
        public int Silence { get; set; }        // Игнорирование/Молчание
    }
}