using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.Data;
using RestaurantBooking.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantBooking.Controllers
{
    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public ReservationsController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        // GET: Reservations
        public async Task<IActionResult> Index()
        {
            var reservations = await _context.Reservations
                .Include(r => r.Table)
                .OrderByDescending(r => r.Date)
                .ThenBy(r => r.Time)
                .ToListAsync();
            return View(reservations);
        }
        
        // GET: Reservations/Create
        public async Task<IActionResult> Create(DateTime? date, int? tableId)
        {
            var tables = await _context.Tables.Where(t => t.IsActive).ToListAsync();
            ViewBag.Tables = tables;
            ViewBag.SelectedDate = date?.ToString("yyyy-MM-dd") ?? DateTime.Today.ToString("yyyy-MM-dd");
            ViewBag.SelectedTableId = tableId;
            
            var model = new Reservation();
            if (tableId.HasValue)
            {
                model.TableId = tableId.Value;
            }
            if (date.HasValue)
            {
                model.Date = date.Value;
            }
            
            return View(model);
        }
        
        // POST: Reservations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Reservation reservation)
        {
            if (ModelState.IsValid)
            {
                // Перевірка чи стіл існує
                var table = await _context.Tables.FindAsync(reservation.TableId);
                if (table == null)
                {
                    ModelState.AddModelError("TableId", "Вибраний стіл не існує");
                    ViewBag.Tables = await _context.Tables.Where(t => t.IsActive).ToListAsync();
                    ViewBag.SelectedDate = reservation.Date.ToString("yyyy-MM-dd");
                    return View(reservation);
                }
                
                // Перевірка чи стіл вільний
                var isBooked = await _context.Reservations.AnyAsync(r =>
                    r.TableId == reservation.TableId &&
                    r.Date.Date == reservation.Date.Date &&
                    r.Time == reservation.Time &&
                    r.Status == "confirmed");
                
                if (isBooked)
                {
                    ModelState.AddModelError("", "Цей стіл вже заброньовано на обраний час. Будь ласка, оберіть інший час або стіл.");
                    ViewBag.Tables = await _context.Tables.Where(t => t.IsActive).ToListAsync();
                    ViewBag.SelectedDate = reservation.Date.ToString("yyyy-MM-dd");
                    return View(reservation);
                }
                
                // Перевірка чи кількість гостей відповідає місткості столу
                if (reservation.Guests > table.Capacity)
                {
                    ModelState.AddModelError("Guests", $"Кількість гостей не може перевищувати місткість столу ({table.Capacity} осіб)");
                    ViewBag.Tables = await _context.Tables.Where(t => t.IsActive).ToListAsync();
                    ViewBag.SelectedDate = reservation.Date.ToString("yyyy-MM-dd");
                    return View(reservation);
                }
                
                reservation.CreatedAt = DateTime.Now;
                reservation.Status = "confirmed";
                _context.Add(reservation);
                await _context.SaveChangesAsync();
                
                TempData["Success"] = "Бронювання успішно створено!";
                return RedirectToAction(nameof(Index));
            }
            
            ViewBag.Tables = await _context.Tables.Where(t => t.IsActive).ToListAsync();
            ViewBag.SelectedDate = reservation.Date.ToString("yyyy-MM-dd");
            return View(reservation);
        }
        
        // GET: Reservations/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Table)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (reservation == null)
            {
                return NotFound();
            }
            
            ViewBag.Tables = await _context.Tables.Where(t => t.IsActive).ToListAsync();
            return View(reservation);
        }
        
        // POST: Reservations/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Reservation reservation)
        {
            if (id != reservation.Id)
            {
                return NotFound();
            }
            
            if (ModelState.IsValid)
            {
                try
                {
                    var existing = await _context.Reservations.FindAsync(id);
                    if (existing == null)
                    {
                        return NotFound();
                    }
                    
                    // Перевірка чи стіл вільний (якщо змінили стіл, час або дату)
                    if (existing.TableId != reservation.TableId || 
                        existing.Date.Date != reservation.Date.Date || 
                        existing.Time != reservation.Time)
                    {
                        var isBooked = await _context.Reservations.AnyAsync(r =>
                            r.TableId == reservation.TableId &&
                            r.Date.Date == reservation.Date.Date &&
                            r.Time == reservation.Time &&
                            r.Status == "confirmed" &&
                            r.Id != id);
                        
                        if (isBooked)
                        {
                            ModelState.AddModelError("", "Цей стіл вже заброньовано на обраний час");
                            ViewBag.Tables = await _context.Tables.Where(t => t.IsActive).ToListAsync();
                            return View(reservation);
                        }
                    }
                    
                    existing.TableId = reservation.TableId;
                    existing.CustomerName = reservation.CustomerName;
                    existing.CustomerPhone = reservation.CustomerPhone;
                    existing.CustomerEmail = reservation.CustomerEmail;
                    existing.Date = reservation.Date;
                    existing.Time = reservation.Time;
                    existing.Guests = reservation.Guests;
                    existing.Notes = reservation.Notes;
                    
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Бронювання оновлено!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Reservations.AnyAsync(e => e.Id == id))
                    {
                        return NotFound();
                    }
                    throw;
                }
            }
            
            ViewBag.Tables = await _context.Tables.Where(t => t.IsActive).ToListAsync();
            return View(reservation);
        }
        
        // POST: Reservations/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                _context.Reservations.Remove(reservation);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Бронювання видалено!";
            }
            return RedirectToAction(nameof(Index));
        }
        
        // GET: Reservations/MyBookings
        public async Task<IActionResult> MyBookings(string phone)
        {
            if (!string.IsNullOrEmpty(phone))
            {
                var bookings = await _context.Reservations
                    .Include(r => r.Table)
                    .Where(r => r.CustomerPhone == phone)
                    .OrderByDescending(r => r.Date)
                    .ThenBy(r => r.Time)
                    .ToListAsync();
                return View(bookings);
            }
            return View(new List<Reservation>());
        }
        
        // GET: Reservations/CheckAvailability
        [HttpGet]
        public async Task<IActionResult> CheckAvailability(int tableId, DateTime date, string time)
        {
            var isBooked = await _context.Reservations.AnyAsync(r =>
                r.TableId == tableId &&
                r.Date.Date == date.Date &&
                r.Time == time &&
                r.Status == "confirmed");
            
            return Json(new { available = !isBooked });
        }
        
        // GET: Reservations/GetAvailableTables
        [HttpGet]
        public async Task<IActionResult> GetAvailableTables(DateTime date, string time, int guests)
        {
            var bookedTableIds = await _context.Reservations
                .Where(r => r.Date.Date == date.Date && r.Time == time && r.Status == "confirmed")
                .Select(r => r.TableId)
                .ToListAsync();
            
            var availableTables = await _context.Tables
                .Where(t => t.IsActive && t.Capacity >= guests && !bookedTableIds.Contains(t.Id))
                .ToListAsync();
            
            return Json(availableTables);
        }
    }
}