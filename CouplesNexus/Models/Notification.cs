namespace CouplesNexus.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public string? UserId { get; set; } // Если null — это глобальное сообщение для всех (на главной)
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Тип уведомления: System (Глобальное), Personal (Личное)
        public string Type { get; set; } = "Personal";
    }
}