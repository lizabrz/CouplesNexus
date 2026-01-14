using CouplesNexus.Data;
using CouplesNexus.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CouplesNexus.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public ProfileController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            // Если юзер вдруг null (сессия умерла), кидаем на логин
            if (user == null) return RedirectToAction("Login", "Account");

            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var result = await _userManager.ChangePasswordAsync(user, oldPassword, newPassword);

            if (result.Succeeded)
                TempData["Success"] = "Пароль успешно изменен.";
            else
                TempData["Error"] = string.Join(", ", result.Errors.Select(e => e.Description));

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> BreakUp()
        {
            var me = await _userManager.GetUserAsync(User);
            if (me == null) return RedirectToAction("Login", "Account");

            if (me.PartnerId != null)
            {
                var partner = await _context.Users.FindAsync(me.PartnerId);
                if (partner != null) partner.PartnerId = null;
                me.PartnerId = null;

                await _context.SaveChangesAsync();
                TempData["Success"] = "Отношения разорваны.";
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> SendFeedback(string message)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            _context.Feedbacks.Add(new Feedback { UserId = user.Id, Message = message });
            await _context.SaveChangesAsync();

            TempData["Success"] = "Сообщение отправлено администрации.";
            return RedirectToAction("Index");
        }
    }
}