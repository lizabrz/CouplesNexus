namespace CouplesNexus.Models.ViewModels
{
    public class AnalyticsViewModel
    {
        public LoveLanguageResult? MyLoveResult { get; set; }
        public LoveLanguageResult? PartnerLoveResult { get; set; }

        public StressTestResult? MyStressResult { get; set; }
        public StressTestResult? PartnerStressResult { get; set; }

        // НОВОЕ
        public ConflictTestResult? MyConflict { get; set; }
        public ConflictTestResult? PartnerConflict { get; set; }

        public string PartnerName { get; set; } = "Партнер";

        public bool HasMyLoveData => MyLoveResult != null;
        public bool HasPartnerLoveData => PartnerLoveResult != null;
        public bool HasMyStressData => MyStressResult != null;
        public bool HasPartnerStressData => PartnerStressResult != null;
        public bool HasMyConflictData => MyConflict != null;
        public bool HasPartnerConflictData => PartnerConflict != null;
    }
}