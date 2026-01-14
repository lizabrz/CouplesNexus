namespace CouplesNexus.Models.ViewModels
{
    public class AnalyticsViewModel
    {
        // === ДАННЫЕ ЯЗЫКОВ ЛЮБВИ ===
        public LoveLanguageResult? MyLoveResult { get; set; }
        public LoveLanguageResult? PartnerLoveResult { get; set; }

        // === ДАННЫЕ СТРЕССА ===
        public StressTestResult? MyStressResult { get; set; }
        public StressTestResult? PartnerStressResult { get; set; }

        // === ОБЩЕЕ ===
        public string PartnerName { get; set; } = "Партнер";

        // Хелперы (есть ли данные?)
        public bool HasMyLoveData => MyLoveResult != null;
        public bool HasPartnerLoveData => PartnerLoveResult != null;

        public bool HasMyStressData => MyStressResult != null;
        public bool HasPartnerStressData => PartnerStressResult != null;
    }
}