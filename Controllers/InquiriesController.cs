using Microsoft.AspNetCore.Mvc;
using SmartTicketingApp.Data;
using SmartTicketingApp.Models;

namespace SmartTicketingApp.Controllers
{
    public class InquiriesController : Controller
    {
        private readonly AppDbContext _context;

        public InquiriesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("GuestEmail,Message,EventID")] Inquiry inquiry, string? returnUrl)
        {
            if (ModelState.IsValid)
            {
                inquiry.InquiryDate = DateTime.Now;
                _context.Add(inquiry);
                await _context.SaveChangesAsync();

                if (!string.IsNullOrEmpty(returnUrl))
                {
                    return LocalRedirect(returnUrl);
                }

                return RedirectToAction("Details", "Events", new { id = inquiry.EventID });
            }

            return RedirectToAction("Index", "Home"); //going back, I might get an error which I'll deal with later
        }
    }
}