using CouplesNexus.Data;
using CouplesNexus.Models;
using CouplesNexus.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CouplesNexus.Controllers
{
    [Authorize]
    public class AnalyticsController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public AnalyticsController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var me = await _userManager.GetUserAsync(User);
            if (me == null) return RedirectToAction("Login", "Account");

            // 1. Мои результаты
            var myLove = await _context.LoveLanguageResults
                .Where(r => r.UserId == me.Id).OrderByDescending(r => r.DateTaken).FirstOrDefaultAsync();

            var myStress = await _context.StressTestResults
                .Where(r => r.UserId == me.Id).OrderByDescending(r => r.DateTaken).FirstOrDefaultAsync();

            // 2. Результаты партнера
            LoveLanguageResult? partnerLove = null;
            StressTestResult? partnerStress = null;
            string partnerName = "Партнер";

            if (me.PartnerId != null)
            {
                var partner = await _context.Users.FindAsync(me.PartnerId);
                if (partner != null)
                {
                    partnerName = partner.UserName ?? "Партнер";

                    partnerLove = await _context.LoveLanguageResults
                        .Where(r => r.UserId == partner.Id).OrderByDescending(r => r.DateTaken).FirstOrDefaultAsync();

                    partnerStress = await _context.StressTestResults
                        .Where(r => r.UserId == partner.Id).OrderByDescending(r => r.DateTaken).FirstOrDefaultAsync();
                }
            }

            // 3. Собираем модель
            var model = new AnalyticsViewModel
            {
                MyLoveResult = myLove,
                PartnerLoveResult = partnerLove,
                MyStressResult = myStress,
                PartnerStressResult = partnerStress,
                PartnerName = partnerName
            };

            return View(model);
        }
    }
}