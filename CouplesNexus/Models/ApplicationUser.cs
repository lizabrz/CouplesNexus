using Microsoft.AspNetCore.Identity;

namespace CouplesNexus.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Добавили Nickname, так как он используется в DbSeeder
        public string Nickname { get; set; } = string.Empty;

        public string InviteCode { get; set; } = string.Empty;

        public string? PartnerId { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        public bool IsBlocked { get; set; } = false;
        public ApplicationUser()
        {
            InviteCode = Guid.NewGuid().ToString().Substring(0, 6).ToUpper();
        }


    }
}