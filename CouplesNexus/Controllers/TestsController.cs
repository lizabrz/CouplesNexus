using CouplesNexus.Data;
using CouplesNexus.Models;
using CouplesNexus.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CouplesNexus.Controllers
{
    [Authorize]
    public class TestsController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public TestsController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // --- ГЛАВНАЯ СТРАНИЦА ТЕСТОВ (Меню) ---
        public IActionResult Index() => View("Menu");

        // --- 1. ЯЗЫКИ ЛЮБВИ ---
        [HttpGet]
        public IActionResult LoveLanguages()
        {
            var questions = QuestionsService.GetQuestions(); // Старый сервис
            return View(questions);
        }

        [HttpPost]
        public async Task<IActionResult> SubmitLove(IFormCollection form)
        {
            var result = new LoveLanguageResult { UserId = _userManager.GetUserId(User), DateTaken = DateTime.UtcNow };
            foreach (var key in form.Keys)
            {
                string val = form[key];
                if (val == "Words") result.WordsOfAffirmation++;
                else if (val == "Time") result.QualityTime++;
                else if (val == "Gifts") result.ReceivingGifts++;
                else if (val == "Acts") result.ActsOfService++;
                else if (val == "Touch") result.PhysicalTouch++;
            }
            _context.LoveLanguageResults.Add(result);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Analytics");
        }

        // --- 2. СТРЕСС ---
        [HttpGet]
        public IActionResult Stress() => View();

        [HttpPost]
        public async Task<IActionResult> SubmitStress(StressTestResult model)
        {
            model.UserId = _userManager.GetUserId(User);
            model.DateTaken = DateTime.UtcNow;
            _context.StressTestResults.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Analytics");
        }

        // --- 3. КОНФЛИКТЫ (НОВОЕ) ---
        [HttpGet]
        public IActionResult Conflict() => View();

        [HttpPost]
        public async Task<IActionResult> SubmitConflict(ConflictTestResult model)
        {
            model.UserId = _userManager.GetUserId(User);
            model.DateTaken = DateTime.UtcNow;
            _context.ConflictTestResults.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Analytics");
        }
    }
}