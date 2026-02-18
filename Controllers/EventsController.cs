using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartTicketingApp.Data;
using SmartTicketingApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace SmartTicketingApp.Controllers
{
    public class EventsController : Controller
    {
        private readonly AppDbContext _context;
        public EventsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? searchString, string? filterCategory, string? filterVenue, decimal? maxPrice)
        {
            var events = from e in _context.Events.Include(c => c.Category) select e;

            if (!string.IsNullOrEmpty(searchString))
            {
                events = events.Where(s => s.Title.Contains(searchString));
            }
            if (!string.IsNullOrEmpty(filterCategory))
            {
                events = events.Where(x => x.Category != null && x.Category.CategoryName == filterCategory);
            }
            if (User?.Identity?.IsAuthenticated == true)
            {
                if (!string.IsNullOrEmpty(filterVenue))
                {
                    events = events.Where(x => x.Venue.Contains(filterVenue));
                }
                if (maxPrice.HasValue)
                {
                    events = events.Where(x => x.Price <= maxPrice);
                }
            }

            ViewData["Categories"] = await _context.Categories.Select(c => c.CategoryName).Distinct().ToListAsync();
            ViewData["Venues"] = await _context.Events.Select(e => e.Venue).Distinct().ToListAsync();

            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentCategory"] = filterCategory;

            return View(await events.OrderBy(e => e.EventDate).ToListAsync());
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["CategoryID"] = new SelectList(_context.Categories, "CategoryID", "CategoryName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("EventID,Title,Description,EventData,Venue,Price,TotalCapacity,CategoryID")] Event @event)
        {
            if (ModelState.IsValid)
            {
                _context.Add(@event);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["CategoryID"] = new SelectList(_context.Categories, "CategoryID", "CategoryName", @event.CategoryID);
            return View(@event);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var @event = await _context.Events
                .Include(e => e.Category)
                .FirstOrDefaultAsync(m => m.EventID == id);

            if (@event == null) return NotFound();

            return View(@event);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var @event = await _context.Events.FindAsync(id);
            if (@event != null)
            {
                _context.Events.Remove(@event);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var @event = await _context.Events
                .Include(e => e.Category)
                .Include(e => e.Reviews).ThenInclude(r => r.User)
                .FirstOrDefaultAsync(m => m.EventID == id);
            
            if (@event == null) return NotFound();
            return View(@event);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var @event = await _context.Events.FindAsync(id);
            if (@event == null) return NotFound();

            ViewData["CategoryID"] = new SelectList(_context.Categories, "CategoryID", "CategoryName", @event.CategoryID);
            return View(@event);  
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("EventID,Title,Description,EventDate,Venue,Price,TotalCapacity,CategoryID")] Event @event)
        {
            if (id != @event.EventID) return NotFound();

            if(ModelState.IsValid)
            {
                try
                {
                    _context.Update(@event);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Events.Any(e => e.EventID == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryID"] = new SelectList(_context.Categories, "CategoryID", "CategoryName", @event.CategoryID);
            return View(@event);
        }
    }
}