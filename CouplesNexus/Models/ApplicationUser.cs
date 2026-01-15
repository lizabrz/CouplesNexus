using Microsoft.AspNetCore.Identity;

namespace CouplesNexus.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Nickname { get; set; } = string.Empty;
        public string InviteCode { get; set; } = string.Empty;
        public string? PartnerId { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        // Статус блокировки
        public bool IsBlocked { get; set; } = false;

        // НОВОЕ: Подтверждение почты
        public string? VerificationCode { get; set; }
        public bool IsEmailVerified { get; set; } = false;

        public ApplicationUser()
        {
            InviteCode = Guid.NewGuid().ToString().Substring(0, 6).ToUpper();
        }
    }
}