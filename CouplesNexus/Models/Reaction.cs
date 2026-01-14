namespace CouplesNexus.Models
{
    public enum ReactionType
    {
        Like,       // 👍
        Love,       // ❤️
        Sad,        // 😢
        Fire        // 🔥
    }

    public class Reaction
    {
        public int Id { get; set; }

        public int DiaryEntryId { get; set; } // К какой записи
        public string UserId { get; set; } = string.Empty; // Кто поставил

        public ReactionType Type { get; set; }
    }
}