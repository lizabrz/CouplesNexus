using CouplesNexus.Data;
using CouplesNexus.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CouplesNexus.Controllers
{
    [Authorize]
    public class NotificationsController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public NotificationsController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var me = await _userManager.GetUserAsync(User);

            // Загружаем личные уведомления И глобальные (System)
            var notes = await _context.Notifications
                .Where(n => n.UserId == me.Id || n.Type == "System")
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            return View(notes);
        }
    }
}