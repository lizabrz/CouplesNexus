namespace CouplesNexus.Models.ViewModels
{
    public class DashboardViewModel
    {
        // Мой код (чтобы дать партнеру)
        public string MyInviteCode { get; set; }

        // Я в паре?
        public bool IsCoupled { get; set; }

        // Имя партнера (если есть)
        public string? PartnerName { get; set; }
    }
}