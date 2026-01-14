using CouplesNexus.Data;
using CouplesNexus.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CouplesNexus.Controllers
{
    [Authorize]
    public class WishlistController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public WishlistController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // sortOrder: date_desc, desire_desc, category, name
        public async Task<IActionResult> Index(string sortOrder)
        {
            var me = await _userManager.GetUserAsync(User);

            // Загружаем МОЙ вишлист
            var myWishes = _context.WishlistItems.Where(w => w.UserId == me.Id);

            // Загружаем ПАРТНЕРА вишлист
            IQueryable<WishlistItem> partnerWishes = null;
            if (me.PartnerId != null)
            {
                partnerWishes = _context.WishlistItems.Where(w => w.UserId == me.PartnerId);
            }

            // Применяем сортировку (одинаковую для обоих списков для простоты)
            myWishes = ApplySort(myWishes, sortOrder);
            if (partnerWishes != null) partnerWishes = ApplySort(partnerWishes, sortOrder);

            var model = new WishlistViewModel
            {
                MyWishes = await myWishes.ToListAsync(),
                PartnerWishes = partnerWishes != null ? await partnerWishes.ToListAsync() : new List<WishlistItem>(),
                CurrentSort = sortOrder
            };

            return View(model);
        }

        private IQueryable<WishlistItem> ApplySort(IQueryable<WishlistItem> list, string sortOrder)
        {
            switch (sortOrder)
            {
                case "desire_desc": return list.OrderByDescending(w => w.Desire);
                case "category": return list.OrderBy(w => w.Category);
                case "name": return list.OrderBy(w => w.Title);
                default: return list.OrderByDescending(w => w.CreatedAt);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(WishlistItem model)
        {
            var me = await _userManager.GetUserAsync(User);
            model.UserId = me.Id;
            model.CreatedAt = DateTime.UtcNow;

            _context.WishlistItems.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var me = await _userManager.GetUserAsync(User);
            var item = await _context.WishlistItems.FindAsync(id);
            if (item != null && item.UserId == me.Id)
            {
                _context.WishlistItems.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }

    public class WishlistViewModel
    {
        public List<WishlistItem> MyWishes { get; set; }
        public List<WishlistItem> PartnerWishes { get; set; }
        public string CurrentSort { get; set; }
    }
}