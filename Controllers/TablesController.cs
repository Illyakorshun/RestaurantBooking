using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.Data;
using RestaurantBooking.Models;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantBooking.Controllers
{
    public class TablesController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public TablesController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        // GET: Tables
        public async Task<IActionResult> Index()
        {
            var tables = await _context.Tables.ToListAsync();
            return View(tables);
        }
        
        // GET: Tables/Create
        public IActionResult Create()
        {
            return View(new Table());
        }
        
        // POST: Tables/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Table table)
        {
            if (ModelState.IsValid)
            {
                _context.Add(table);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Стіл \"{table.Name}\" успішно додано!";
                return RedirectToAction(nameof(Index));
            }
            return View(table);
        }
        
        // GET: Tables/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var table = await _context.Tables.FindAsync(id);
            if (table == null)
            {
                TempData["Error"] = "Стіл не знайдено";
                return RedirectToAction(nameof(Index));
            }
            return View(table);
        }
        
        // POST: Tables/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Table table)
        {
            if (id != table.Id)
            {
                return NotFound();
            }
            
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(table);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Стіл \"{table.Name}\" успішно оновлено!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Tables.Any(e => e.Id == id))
                    {
                        TempData["Error"] = "Стіл не знайдено";
                        return RedirectToAction(nameof(Index));
                    }
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(table);
        }
        
        // POST: Tables/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var table = await _context.Tables.FindAsync(id);
            if (table != null)
            {
                _context.Tables.Remove(table);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Стіл \"{table.Name}\" видалено!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}