using CouplesNexus.Data;
using CouplesNexus.Models;
using CouplesNexus.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace CouplesNexus.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _logger = logger;
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // 1. Если не вошел - показываем Лендинг
            if (!User.Identity.IsAuthenticated)
            {
                return View("Landing");
            }

            // 2. Получаем пользователя
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            // 3. НОВОЕ: Проверяем наличие глобального сообщения от Админа
            var globalMsg = await _context.Notifications
                .Where(n => n.Type == "System")
                .OrderByDescending(n => n.CreatedAt)
                .FirstOrDefaultAsync();

            ViewBag.GlobalMessage = globalMsg?.Message; // Передаем во View

            // 4. Логика партнерства
            var model = new DashboardViewModel
            {
                MyInviteCode = user.InviteCode,
                IsCoupled = user.PartnerId != null
            };

            if (model.IsCoupled)
            {
                var partner = await _context.Users.FirstOrDefaultAsync(u => u.Id == user.PartnerId);
                model.PartnerName = partner?.UserName ?? "Неизвестный";
            }

            return View(model);
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult About()
        {
            return View();
        }
    }
}