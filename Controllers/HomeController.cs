using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SmartTicketingApp.Models;
using SmartTicketingApp.Data;
using Microsoft.EntityFrameworkCore;

namespace SmartTicketingApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

            public HomeController(ILogger<HomeController> logger, AppDbContext context)
            {
                _logger = logger;
                _context = context;
            }

            public async Task<IActionResult> Index()
            {
                var upcomingEvents = await _context.Events
                    .Include(e => e.Category)
                    .Where(e => e.EventDate >= DateTime.Now)
                    .OrderBy(e => e.EventDate)
                    .Take(3)
                    .ToListAsync();

                return View(upcomingEvents);
            }

            public IActionResult Privacy()
            {
                return View();
            }

            [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
            public IActionResult Error()
            {
                return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            }
    }
}
