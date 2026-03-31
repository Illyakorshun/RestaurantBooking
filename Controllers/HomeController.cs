using Microsoft.AspNetCore.Mvc;
using RestaurantBooking.Data;
using System.Linq;

namespace RestaurantBooking.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        public IActionResult Index()
        {
            ViewBag.TablesCount = _context.Tables.Count(t => t.IsActive);
            ViewBag.BookingsToday = _context.Reservations
                .Count(r => r.Date.Date == System.DateTime.Today);
            return View();
        }
    }
}