using CouplesNexus.Data;
using CouplesNexus.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CouplesNexus.Controllers
{
    [Authorize]
    public class CalendarController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public CalendarController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public IActionResult Index() => View();

        [HttpGet]
        public async Task<IActionResult> GetEvents()
        {
            var me = await _userManager.GetUserAsync(User);
            var myEvents = await _context.CalendarEvents.Where(e => e.UserId == me.Id)
                .Select(e => new { id = e.Id, title = e.Title, start = e.Start, description = e.Description, color = e.IsPublic ? "#198754" : "#6c757d", extendedProps = new { isMine = true, description = e.Description } }).ToListAsync();

            if (me.PartnerId != null)
            {
                var partnerEvents = await _context.CalendarEvents.Where(e => e.UserId == me.PartnerId && e.IsPublic)
                    .Select(e => new { id = e.Id, title = "❤️ " + e.Title, start = e.Start, description = e.Description, color = "#dc3545", extendedProps = new { isMine = false, description = e.Description } }).ToListAsync();
                myEvents.AddRange(partnerEvents);
            }
            return Json(myEvents);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CalendarEvent model)
        {
            if (string.IsNullOrEmpty(model.Title)) return BadRequest();
            var me = await _userManager.GetUserAsync(User);
            model.UserId = me.Id;

            _context.CalendarEvents.Add(model);
            await _context.SaveChangesAsync();

            // === УВЕДОМЛЕНИЕ ПАРТНЕРУ ===
            if (model.IsPublic && me.PartnerId != null)
            {
                _context.Notifications.Add(new Notification
                {
                    UserId = me.PartnerId,
                    Type = "Personal",
                    Message = $"📅 {me.UserName} добавил(а) событие: {model.Title}",
                    CreatedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
            }

            return Ok(new { status = "created" });
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] int id)
        {
            var me = await _userManager.GetUserAsync(User);
            var evt = await _context.CalendarEvents.FindAsync(id);
            if (evt != null && evt.UserId == me.Id)
            {
                _context.CalendarEvents.Remove(evt);
                await _context.SaveChangesAsync();
                return Ok();
            }
            return BadRequest();
        }
    }
}