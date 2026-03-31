using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.Data;
using RestaurantBooking.Models;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantBooking.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public ReviewsController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        // GET: Reviews
        public async Task<IActionResult> Index()
        {
            var reviews = await _context.Reviews
                .Where(r => r.IsApproved)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            
            ViewBag.AverageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;
            ViewBag.TotalReviews = reviews.Count;
            ViewBag.RatingDistribution = new int[5];
            
            foreach (var review in reviews)
            {
                ViewBag.RatingDistribution[review.Rating - 1]++;
            }
            
            return View(reviews);
        }
        
        // GET: Reviews/Create
        public IActionResult Create(int? bookingId)
        {
            ViewBag.BookingId = bookingId;
            return View(new Review());
        }
        
        // POST: Reviews/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Review review)
        {
            if (ModelState.IsValid)
            {
                review.CreatedAt = DateTime.Now;
                review.IsApproved = false; // Потребує модерації
                _context.Add(review);
                await _context.SaveChangesAsync();
                
                TempData["Success"] = "Дякуємо за ваш відгук! Він буде опублікований після модерації.";
                return RedirectToAction(nameof(Index));
            }
            return View(review);
        }
        
        // Admin: Manage Reviews
        [HttpGet]
        public async Task<IActionResult> Manage()
        {
            var reviews = await _context.Reviews
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            return View(reviews);
        }
        
        // POST: Reviews/Approve
        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review != null)
            {
                review.IsApproved = true;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Відгук опубліковано";
            }
            return RedirectToAction(nameof(Manage));
        }
        
        // POST: Reviews/Delete
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review != null)
            {
                _context.Reviews.Remove(review);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Відгук видалено";
            }
            return RedirectToAction(nameof(Manage));
        }
        
        // GET: Reviews/GetStats
        [HttpGet]
        public async Task<IActionResult> GetStats()
        {
            var reviews = await _context.Reviews.Where(r => r.IsApproved).ToListAsync();
            var stats = new
            {
                average = reviews.Any() ? reviews.Average(r => r.Rating) : 0,
                total = reviews.Count,
                distribution = Enumerable.Range(1, 5).Select(r => reviews.Count(x => x.Rating == r)).ToArray()
            };
            return Json(stats);
        }
    }
}