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

        // === ТЕСТ 1: ЯЗЫКИ ЛЮБВИ ===
        [HttpGet]
        public IActionResult Index()
        {
            var questions = QuestionsService.GetQuestions();
            return View(questions);
        }

        [HttpPost]
        public async Task<IActionResult> Submit(IFormCollection form)
        {
            var result = new LoveLanguageResult
            {
                UserId = _userManager.GetUserId(User),
                DateTaken = DateTime.UtcNow
            };

            foreach (var key in form.Keys)
            {
                string answerValue = form[key];
                switch (answerValue)
                {
                    case "Words": result.WordsOfAffirmation++; break;
                    case "Time": result.QualityTime++; break;
                    case "Gifts": result.ReceivingGifts++; break;
                    case "Acts": result.ActsOfService++; break;
                    case "Touch": result.PhysicalTouch++; break;
                }
            }

            _context.LoveLanguageResults.Add(result);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Analytics"); // Сразу в аналитику
        }

        // === ТЕСТ 2: СТРЕСС-ФАКТОРЫ (НОВОЕ) ===
        [HttpGet]
        public IActionResult Stress()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SubmitStress(StressTestResult model)
        {
            // Привязываем результат к текущему юзеру
            model.UserId = _userManager.GetUserId(User);
            model.DateTaken = DateTime.UtcNow;

            _context.StressTestResults.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Analytics"); // Сразу в аналитику
        }
    }
}