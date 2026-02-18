using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartTicketingApp.Data;
using SmartTicketingApp.Models;
using System.Security.Claims;

namespace SmartTicketingApp.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly AppDbContext _context;

        public BookingsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Create(int? eventId)
        {
            if (eventId == null) return NotFound();

            var @event = await _context.Events
                .Include(e => e.Category)
                .FirstOrDefaultAsync(m => m.EventID == eventId);
            
            if (@event == null) return NotFound();

            var booking = new Booking
            {
                EventID = @event.EventID,
                Event = @event,
                SeatCount = 1,
                BookingDate = DateTime.Now
            };

            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EventID,SeatCount,SeatType")] Booking booking)
        {
            var userIdString = User.FindFirstValue("UserID"); // I suppose from the cookies, like we were instructed
            if (string.IsNullOrEmpty(userIdString))
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = int.Parse(userIdString);

            var eventFromDb = await _context.Events.FindAsync(booking.EventID);

            if (eventFromDb == null) return NotFound();

            if (eventFromDb.TotalCapacity < booking.SeatCount)
            {
                ModelState.AddModelError("", "Not enough seats available!");
                booking.Event = eventFromDb;
                return View(booking);
            }

            booking.UserID = userId;
            booking.BookingDate = DateTime.Now;

            eventFromDb.TotalCapacity -= booking.SeatCount;

            ModelState.Remove("User");
            ModelState.Remove("Event");

            if (ModelState.IsValid)
            {
                _context.Add(booking);
                _context.Update(eventFromDb);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Details), new { id = booking.BookingID });
            }
            booking.Event = eventFromDb;
            return View(booking);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
             var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.User)
                .FirstOrDefaultAsync(m => m.BookingID == id);

                if (booking == null) return NotFound();

                var userIdString = User.FindFirstValue("UserID");

                if (string.IsNullOrEmpty(userIdString))
                {
                    return RedirectToAction ("Login", "Account");
                }

                int currentUserId = int.Parse(userIdString);

                if (booking.UserID != currentUserId && !User.IsInRole("Admin"))
                {
                    return RedirectToAction("AccessDenied", "Account");
                }

                return View(booking);
        }

        public async Task<IActionResult> Index()
        {
            var userIdString = User.FindFirstValue("UserID");
            if (string.IsNullOrEmpty(userIdString)) return RedirectToAction("Login", "Account");
            int userId = int.Parse(userIdString);

            var myBookings = await _context.Bookings
                .Include(b => b.Event)
                .Where(b => b.UserID == userId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return View(myBookings);
        }
    }
}