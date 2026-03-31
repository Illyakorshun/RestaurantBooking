using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.Data;
using RestaurantBooking.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantBooking.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        // GET: Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var today = DateTime.Today;
            var weekStart = today.AddDays(-(int)today.DayOfWeek + 1);
            var monthStart = new DateTime(today.Year, today.Month, 1);
            var yearStart = new DateTime(today.Year, 1, 1);
            
            // Статистика столів
            ViewBag.TotalTables = await _context.Tables.CountAsync();
            ViewBag.ActiveTables = await _context.Tables.CountAsync(t => t.IsActive);
            
            // Статистика бронювань
            ViewBag.TotalBookings = await _context.Reservations.CountAsync();
            ViewBag.TodayBookings = await _context.Reservations.CountAsync(r => r.Date.Date == today);
            ViewBag.WeekBookings = await _context.Reservations.CountAsync(r => r.Date >= weekStart);
            ViewBag.MonthBookings = await _context.Reservations.CountAsync(r => r.Date >= monthStart);
            ViewBag.YearBookings = await _context.Reservations.CountAsync(r => r.Date >= yearStart);
            
            // Статистика гостей
            ViewBag.TotalGuests = await _context.Reservations.SumAsync(r => r.Guests);
            ViewBag.TodayGuests = await _context.Reservations.Where(r => r.Date.Date == today).SumAsync(r => r.Guests);
            
            // Статистика відгуків
            ViewBag.TotalReviews = await _context.Reviews.CountAsync();
            ViewBag.AverageRating = await _context.Reviews.Where(r => r.IsApproved).AverageAsync(r => (double?)r.Rating) ?? 0;
            ViewBag.PendingReviews = await _context.Reviews.CountAsync(r => !r.IsApproved);
            
            // Популярний час
            var popularTime = await _context.Reservations
                .GroupBy(r => r.Time)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefaultAsync();
            ViewBag.PopularTime = popularTime ?? "Немає даних";
            
            // Популярний стіл
            var popularTable = await _context.Reservations
                .Include(r => r.Table)
                .GroupBy(r => r.TableId)
                .OrderByDescending(g => g.Count())
                .Select(g => g.First().Table != null ? g.First().Table.Name : "Невідомо")
                .FirstOrDefaultAsync();
            ViewBag.PopularTable = popularTable ?? "Немає даних";
            
            return View();
        }
        
        // GET: Admin/GetBookingsData (для графіків)
        [HttpGet]
        public async Task<IActionResult> GetBookingsData()
        {
            var last7Days = Enumerable.Range(0, 7)
                .Select(i => DateTime.Today.AddDays(-i))
                .OrderBy(d => d)
                .ToList();
            
            var dates = last7Days.Select(d => d.ToString("dd.MM")).ToArray();
            var counts = new int[7];
            
            for (int i = 0; i < last7Days.Count; i++)
            {
                counts[i] = await _context.Reservations
                    .CountAsync(r => r.Date.Date == last7Days[i].Date);
            }
            
            var timeStats = await _context.Reservations
                .GroupBy(r => r.Time)
                .Select(g => new { Time = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .Take(5)
                .ToListAsync();
            
            var monthlyStats = new int[12];
            for (int m = 1; m <= 12; m++)
            {
                monthlyStats[m - 1] = await _context.Reservations
                    .CountAsync(r => r.Date.Month == m && r.Date.Year == DateTime.Today.Year);
            }
            
            return Json(new
            {
                dates,
                counts,
                times = timeStats.Select(t => t.Time).ToArray(),
                timeCounts = timeStats.Select(t => t.Count).ToArray(),
                monthlyStats
            });
        }
        
        // GET: Admin/GetRevenueData
        [HttpGet]
        public async Task<IActionResult> GetRevenueData()
        {
            // Демо дані про виручку (можна розширити з реальними замовленнями)
            var revenue = new[] { 12500, 14800, 13200, 15600, 18900, 21300, 19800 };
            var days = new[] { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Нд" };
            
            return Json(new { days, revenue });
        }
        
        // GET: Admin/Reports
        public IActionResult Reports()
        {
            return View();
        }
        
        // POST: Admin/GenerateReport
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerateReport(DateTime dateFrom, DateTime dateTo, string reportType)
        {
            var bookings = await _context.Reservations
                .Include(r => r.Table)
                .Where(r => r.Date >= dateFrom && r.Date <= dateTo)
                .OrderBy(r => r.Date)
                .ToListAsync();
            
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Звіт за період: {dateFrom:dd.MM.yyyy} - {dateTo:dd.MM.yyyy}");
            sb.AppendLine($"Тип звіту: {(reportType == "bookings" ? "Детальний звіт по бронюваннях" : "Статистика по днях")}");
            sb.AppendLine($"Дата генерації: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            sb.AppendLine(new string('-', 80));
            sb.AppendLine();
            
            if (reportType == "bookings")
            {
                sb.AppendLine("Детальний звіт по бронюваннях:");
                sb.AppendLine("Дата\tЧас\tГість\tТелефон\tСтіл\tГостей\tСтатус\tПобажання");
                sb.AppendLine(new string('-', 100));
                
                foreach (var b in bookings)
                {
                    sb.AppendLine($"{b.Date:dd.MM.yyyy}\t{b.Time}\t{b.CustomerName}\t{b.CustomerPhone}\t{(b.Table?.Name ?? "Невідомо")}\t{b.Guests}\t{b.Status}\t{b.Notes}");
                }
                
                sb.AppendLine();
                sb.AppendLine(new string('-', 80));
                sb.AppendLine($"Всього бронювань: {bookings.Count}");
                sb.AppendLine($"Всього гостей: {bookings.Sum(b => b.Guests)}");
                sb.AppendLine($"Середня кількість гостей: {(bookings.Any() ? bookings.Average(b => b.Guests).ToString("0.0") : "0")}");
            }
            else if (reportType == "statistics")
            {
                var dailyStats = bookings.GroupBy(b => b.Date.Date)
                    .Select(g => new { Date = g.Key, Count = g.Count(), Guests = g.Sum(x => x.Guests) })
                    .OrderBy(g => g.Date);
                
                sb.AppendLine("Статистика по днях:");
                sb.AppendLine("Дата\tБронювань\tГостей\tСередня кількість гостей");
                sb.AppendLine(new string('-', 70));
                
                foreach (var stat in dailyStats)
                {
                    var avg = stat.Count > 0 ? (stat.Guests / (double)stat.Count).ToString("0.0") : "0";
                    sb.AppendLine($"{stat.Date:dd.MM.yyyy}\t{stat.Count}\t{stat.Guests}\t{avg}");
                }
                
                sb.AppendLine();
                sb.AppendLine(new string('-', 80));
                sb.AppendLine($"Всього днів: {dailyStats.Count()}");
                sb.AppendLine($"Всього бронювань: {bookings.Count}");
                sb.AppendLine($"Всього гостей: {bookings.Sum(b => b.Guests)}");
                
                // Статистика по годинах
                var hourStats = bookings.GroupBy(b => b.Time)
                    .Select(g => new { Time = g.Key, Count = g.Count() })
                    .OrderByDescending(g => g.Count);
                
                sb.AppendLine();
                sb.AppendLine("Статистика по годинах:");
                foreach (var stat in hourStats)
                {
                    sb.AppendLine($"  {stat.Time}: {stat.Count} бронювань");
                }
                
                // Статистика по столах
                var tableStats = bookings.GroupBy(b => b.TableId)
                    .Select(g => new { TableId = g.Key, TableName = g.First().Table?.Name ?? "Невідомо", Count = g.Count() })
                    .OrderByDescending(g => g.Count);
                
                sb.AppendLine();
                sb.AppendLine("Статистика по столах:");
                foreach (var stat in tableStats)
                {
                    sb.AppendLine($"  {stat.TableName}: {stat.Count} бронювань");
                }
            }
            
            var bytes = System.Text.Encoding.UTF8.GetBytes(sb.ToString());
            var fileName = $"report_{reportType}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            return File(bytes, "text/csv; charset=utf-8", fileName);
        }
        
        // GET: Admin/GetPopularTimes
        [HttpGet]
        public async Task<IActionResult> GetPopularTimes()
        {
            var popularTimes = await _context.Reservations
                .GroupBy(r => r.Time)
                .Select(g => new { Time = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .Take(5)
                .ToListAsync();
            
            return Json(popularTimes);
        }
        
        // GET: Admin/GetTableStats
        [HttpGet]
        public async Task<IActionResult> GetTableStats()
        {
            var tableStats = await _context.Tables
                .Select(t => new
                {
                    TableName = t.Name,
                    TotalBookings = t.Reservations.Count,
                    Capacity = t.Capacity,
                    IsActive = t.IsActive
                })
                .ToListAsync();
            
            return Json(tableStats);
        }
        
        // GET: Admin/GetDailyStats
        [HttpGet]
        public async Task<IActionResult> GetDailyStats(DateTime? date)
        {
            var targetDate = date ?? DateTime.Today;
            
            var stats = new
            {
                Date = targetDate.ToString("dd.MM.yyyy"),
                TotalBookings = await _context.Reservations.CountAsync(r => r.Date.Date == targetDate),
                TotalGuests = await _context.Reservations.Where(r => r.Date.Date == targetDate).SumAsync(r => r.Guests),
                PopularTime = await _context.Reservations
                    .Where(r => r.Date.Date == targetDate)
                    .GroupBy(r => r.Time)
                    .OrderByDescending(g => g.Count())
                    .Select(g => g.Key)
                    .FirstOrDefaultAsync(),
                AvailableTables = await _context.Tables.CountAsync(t => t.IsActive)
            };
            
            return Json(stats);
        }
    }
}