using CouplesNexus.Data;
using CouplesNexus.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CouplesNexus.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public AdminController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // ГЛАВНАЯ СТРАНИЦА АДМИНКИ
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            var model = new List<AdminUserViewModel>();

            foreach (var u in users)
            {
                model.Add(new AdminUserViewModel
                {
                    Id = u.Id ?? "",
                    Email = u.Email ?? "No Email",
                    RegistrationDate = u.RegistrationDate,
                    IsCoupled = u.PartnerId != null,

                    // ИСПРАВЛЕНИЕ: Добавили это поле
                    IsBlocked = u.IsBlocked,

                    HasPassedLoveTest = await _context.LoveLanguageResults.AnyAsync(r => r.UserId == u.Id),
                    HasPassedStressTest = await _context.StressTestResults.AnyAsync(r => r.UserId == u.Id)
                });
            }
            return View(model);
        }

        // ОТЗЫВЫ
        public async Task<IActionResult> Feedbacks()
        {
            var list = await _context.Feedbacks.ToListAsync();
            return View(list);
        }

        // БЛОКИРОВКА
        [HttpPost]
        public async Task<IActionResult> ToggleBlock(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                user.IsBlocked = !user.IsBlocked;
                if (user.IsBlocked) await _userManager.UpdateSecurityStampAsync(user); // Сброс сессии
                await _userManager.UpdateAsync(user);
            }
            return RedirectToAction("Index");
        }

        // УДАЛЕНИЕ
        [HttpPost]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null) await _userManager.DeleteAsync(user);
            return RedirectToAction("Index");
        }

        // ГЛОБАЛЬНОЕ УВЕДОМЛЕНИЕ
        [HttpPost]
        public async Task<IActionResult> CreateGlobalNotification(string message)
        {
            _context.Notifications.Add(new Notification
            {
                Message = message,
                Type = "System",
                CreatedAt = DateTime.UtcNow,
                UserId = null
            });
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // ЛИЧНОЕ УВЕДОМЛЕНИЕ
        [HttpPost]
        public async Task<IActionResult> SendPersonalNotification(string userId, string message)
        {
            _context.Notifications.Add(new Notification
            {
                Message = message,
                Type = "Personal",
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }

    // VIEW MODEL (Класс для передачи данных на страницу)
    public class AdminUserViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public bool IsCoupled { get; set; }

        // ИСПРАВЛЕНИЕ: Добавили поле IsBlocked, которого не хватало
        public bool IsBlocked { get; set; }

        public bool HasPassedLoveTest { get; set; }
        public bool HasPassedStressTest { get; set; }
    }
}