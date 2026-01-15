using System;
using System.ComponentModel.DataAnnotations;

namespace CouplesNexus.Models
{
    public class ConflictTestResult
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public DateTime DateTaken { get; set; } = DateTime.UtcNow;

        // Стратегии (0-10 баллов)
        public int Avoiding { get; set; }      // Избегание
        public int Yielding { get; set; }      // Уступчивость
        public int Fighting { get; set; }      // Соперничество/Борьба
        public int Cooperating { get; set; }   // Сотрудничество
        public int Compromising { get; set; }  // Компромисс
    }
}