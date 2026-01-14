using System;
using System.ComponentModel.DataAnnotations;

namespace CouplesNexus.Models
{
    public class Feedback
    {
        public int Id { get; set; }

        // Исправление: инициализация
        public string UserId { get; set; } = string.Empty;

        // Исправление: инициализация
        public string Message { get; set; } = string.Empty;

        public DateTime DateSent { get; set; } = DateTime.UtcNow;
    }
}