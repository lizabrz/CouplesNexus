using CouplesNexus.Data;
using CouplesNexus.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CouplesNexus.Controllers
{
    [Authorize] // Только для вошедших пользователей
    public class PartnerController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public PartnerController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Connect(string partnerCode)
        {
            // 1. Кто Я?
            var me = await _userManager.GetUserAsync(User);

            // 2. Валидация: код не пустой?
            if (string.IsNullOrWhiteSpace(partnerCode))
            {
                TempData["Error"] = "Введите код партнера!";
                return RedirectToAction("Index", "Home");
            }

            // 3. Ищем партнера в базе
            // Важно: Trim() убирает пробелы, ToUpper() делает буквы заглавными
            var partner = await _context.Users
                .FirstOrDefaultAsync(u => u.InviteCode == partnerCode.Trim().ToUpper());

            // 4. ПРОВЕРКИ (Самое важное для курсовой)

            if (partner == null)
            {
                TempData["Error"] = "Пользователь с таким кодом не найден.";
                return RedirectToAction("Index", "Home");
            }

            if (partner.Id == me.Id)
            {
                TempData["Error"] = "Вы не можете создать пару с самим собой :)";
                return RedirectToAction("Index", "Home");
            }

            if (partner.PartnerId != null)
            {
                TempData["Error"] = "Этот пользователь уже состоит в отношениях!";
                return RedirectToAction("Index", "Home");
            }

            // 5. МАГИЯ СВЯЗЫВАНИЯ
            me.PartnerId = partner.Id;
            partner.PartnerId = me.Id;

            // Сохраняем изменения в БД
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Поздравляем! Вы теперь в паре с {partner.UserName}";
            return RedirectToAction("Index", "Home");
        }
    }
}