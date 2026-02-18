using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SmartTicketingApp.Data;
using SmartTicketingApp.Models;
using System.Security.Claims;

namespace SmartTicketingApp.Controllers
{
    [Authorize]
    public class ReviewsController : Controller
    {
        private readonly AppDbContext _context;

        public ReviewsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Create(int eventId)
        {
            var review = new Review {EventID = eventId};
            return View(review);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Review review)
        {
            var userIdString = User.FindFirstValue("UserID");
            if (string.IsNullOrEmpty(userIdString)) return RedirectToAction("Login", "Account");

            review.UserID = int.Parse(userIdString);
            review.DatePosted = DateTime.Now;

            ModelState.Remove("User");
            ModelState.Remove("Event");

            if (ModelState.IsValid)
            {
                _context.Add(review);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Bookings");
            }
            return View(review);
        }
    }
}