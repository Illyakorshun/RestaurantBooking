using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.Data;
using RestaurantBooking.Models;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantBooking.Controllers
{
    public class MenuController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public MenuController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        // GET: Menu
        public async Task<IActionResult> Index(string category = "all")
        {
            var query = _context.MenuItems.Where(m => m.IsAvailable).AsQueryable();
            
            if (category != "all")
            {
                query = query.Where(m => m.Category == category);
            }
            
            var items = await query.ToListAsync();
            
            ViewBag.CurrentCategory = category;
            ViewBag.Categories = new[] 
            { 
                new { Value = "all", Name = "Всі страви" },
                new { Value = "starter", Name = "Закуски" },
                new { Value = "main", Name = "Основні страви" },
                new { Value = "dessert", Name = "Десерти" },
                new { Value = "drink", Name = "Напої" },
                new { Value = "special", Name = "Спеціальні пропозиції" }
            };
            
            return View(items);
        }
        
        // Admin: Manage Menu
        public async Task<IActionResult> Manage()
        {
            var items = await _context.MenuItems.ToListAsync();
            return View(items);
        }
        
        // GET: Menu/Create
        public IActionResult Create()
        {
            return View(new MenuItem());
        }
        
        // POST: Menu/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MenuItem item)
        {
            if (ModelState.IsValid)
            {
                _context.Add(item);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Страву додано до меню";
                return RedirectToAction(nameof(Manage));
            }
            return View(item);
        }
        
        // GET: Menu/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.MenuItems.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }
        
        // POST: Menu/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MenuItem item)
        {
            if (id != item.Id) return NotFound();
            
            if (ModelState.IsValid)
            {
                _context.Update(item);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Страву оновлено";
                return RedirectToAction(nameof(Manage));
            }
            return View(item);
        }
        
        // POST: Menu/Delete/5
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.MenuItems.FindAsync(id);
            if (item != null)
            {
                _context.MenuItems.Remove(item);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Страву видалено";
            }
            return RedirectToAction(nameof(Manage));
        }
    }
}