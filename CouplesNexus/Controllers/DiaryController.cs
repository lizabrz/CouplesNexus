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
    public class DiaryController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public DiaryController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // GET: Дневник + Поиск
        public async Task<IActionResult> Index(string? searchQuery, DateTime? searchDate)
        {
            var me = await _userManager.GetUserAsync(User);
            if (me == null) return RedirectToAction("Login", "Account");

            // 1. Формируем запрос для МОИХ записей
            var myQuery = _context.DiaryEntries
                .Where(e => e.UserId == me.Id)
                .Include(e => e.Reactions)
                .AsQueryable();

            // 2. Формируем запрос для ПАРТНЕРА
            IQueryable<DiaryEntry> partnerQuery = null;
            string partnerName = "Партнер";

            if (me.PartnerId != null)
            {
                var partner = await _context.Users.FindAsync(me.PartnerId);
                partnerName = partner?.UserName ?? "Партнер";

                partnerQuery = _context.DiaryEntries
                    .Where(e => e.UserId == me.PartnerId && e.IsPublic)
                    .Include(e => e.Reactions)
                    .AsQueryable();
            }

            // 3. ПРИМЕНЯЕМ ФИЛЬТРЫ
            if (!string.IsNullOrEmpty(searchQuery))
            {
                myQuery = myQuery.Where(e => e.Content.Contains(searchQuery));
                if (partnerQuery != null)
                    partnerQuery = partnerQuery.Where(e => e.Content.Contains(searchQuery));
            }

            if (searchDate.HasValue)
            {
                var dateStart = searchDate.Value.Date;
                var dateEnd = dateStart.AddDays(1);

                myQuery = myQuery.Where(e => e.CreatedAt >= dateStart && e.CreatedAt < dateEnd);
                if (partnerQuery != null)
                    partnerQuery = partnerQuery.Where(e => e.CreatedAt >= dateStart && e.CreatedAt < dateEnd);
            }

            // 4. Выгружаем данные
            var model = new DiaryViewModel
            {
                MyEntries = await myQuery.OrderByDescending(e => e.CreatedAt).ToListAsync(),
                PartnerEntries = partnerQuery != null
                    ? await partnerQuery.OrderByDescending(e => e.CreatedAt).ToListAsync()
                    : new List<DiaryEntry>(),
                PartnerName = partnerName,
                SearchQuery = searchQuery,
                SearchDate = searchDate
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(string content, bool isPublic)
        {
            if (string.IsNullOrWhiteSpace(content)) return RedirectToAction("Index");

            var me = await _userManager.GetUserAsync(User);
            var entry = new DiaryEntry
            {
                UserId = me.Id,
                Content = content,
                IsPublic = isPublic,
                CreatedAt = DateTime.UtcNow
            };

            _context.DiaryEntries.Add(entry);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var me = await _userManager.GetUserAsync(User);
            var entry = await _context.DiaryEntries.FindAsync(id);

            if (entry != null && entry.UserId == me.Id)
            {
                _context.DiaryEntries.Remove(entry);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> React(int entryId, ReactionType type)
        {
            var me = await _userManager.GetUserAsync(User);

            var existing = await _context.Reactions
                .FirstOrDefaultAsync(r => r.DiaryEntryId == entryId && r.UserId == me.Id);

            if (existing != null)
            {
                if (existing.Type == type) _context.Reactions.Remove(existing);
                else existing.Type = type;
            }
            else
            {
                _context.Reactions.Add(new Reaction
                {
                    DiaryEntryId = entryId,
                    UserId = me.Id,
                    Type = type
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}