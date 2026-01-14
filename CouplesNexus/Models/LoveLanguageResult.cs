namespace CouplesNexus.Models
{
    public class LoveLanguageResult
    {
        public int Id { get; set; }
        // Можно сделать nullable (?), если вдруг юзер удалится, но лучше так:
        public string UserId { get; set; } = string.Empty;

        public DateTime DateTaken { get; set; } = DateTime.UtcNow;
        public int WordsOfAffirmation { get; set; }
        public int QualityTime { get; set; }
        public int ReceivingGifts { get; set; }
        public int ActsOfService { get; set; }
        public int PhysicalTouch { get; set; }
    }
}