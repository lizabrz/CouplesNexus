using CouplesNexus.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CouplesNexus.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Психология
        public DbSet<LoveLanguageResult> LoveLanguageResults { get; set; }
        public DbSet<StressTestResult> StressTestResults { get; set; }

        // Соцсеть
        public DbSet<DiaryEntry> DiaryEntries { get; set; }
        public DbSet<Reaction> Reactions { get; set; }
        public DbSet<CalendarEvent> CalendarEvents { get; set; }

        // Админка и Фидбек (НОВОЕ)
        public DbSet<Feedback> Feedbacks { get; set; }

        // НОВЫЕ ТАБЛИЦЫ
        public DbSet<WishlistItem> WishlistItems { get; set; }
        public DbSet<Notification> Notifications { get; set; }
    }
}