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

            // 1. Мои данные
            var myLove = await _context.LoveLanguageResults.Where(r => r.UserId == me.Id).OrderByDescending(r => r.DateTaken).FirstOrDefaultAsync();
            var myStress = await _context.StressTestResults.Where(r => r.UserId == me.Id).OrderByDescending(r => r.DateTaken).FirstOrDefaultAsync();
            var myConflict = await _context.ConflictTestResults.Where(r => r.UserId == me.Id).OrderByDescending(r => r.DateTaken).FirstOrDefaultAsync();

            // 2. Данные партнера
            LoveLanguageResult? pLove = null;
            StressTestResult? pStress = null;
            ConflictTestResult? pConflict = null;
            string partnerName = "Партнер";

            if (me.PartnerId != null)
            {
                var partner = await _context.Users.FindAsync(me.PartnerId);
                if (partner != null)
                {
                    partnerName = partner.UserName ?? "Партнер";
                    pLove = await _context.LoveLanguageResults.Where(r => r.UserId == partner.Id).OrderByDescending(r => r.DateTaken).FirstOrDefaultAsync();
                    pStress = await _context.StressTestResults.Where(r => r.UserId == partner.Id).OrderByDescending(r => r.DateTaken).FirstOrDefaultAsync();
                    pConflict = await _context.ConflictTestResults.Where(r => r.UserId == partner.Id).OrderByDescending(r => r.DateTaken).FirstOrDefaultAsync();
                }
            }

            var model = new AnalyticsViewModel
            {
                MyLoveResult = myLove,
                PartnerLoveResult = pLove,
                MyStressResult = myStress,
                PartnerStressResult = pStress,
                MyConflict = myConflict,
                PartnerConflict = pConflict,
                PartnerName = partnerName
            };
            return View(model);
        }
    }
}