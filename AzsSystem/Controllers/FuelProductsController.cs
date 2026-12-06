using AzsSystem.Data;
using AzsSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AzsSystem.Controllers
{
    [Authorize(Roles = Roles.Administrator)]
    public class FuelProductsController : Controller
    {
        private readonly AppDbContext _context;

        public FuelProductsController(AppDbContext context)
        {
            _context = context;
        }

        // Список ГСМ с поиском, фильтром и сортировкой
        public async Task<IActionResult> Index(string? search, bool lowOnly, string? sort)
        {
            var query = _context.FuelProducts.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.Name.Contains(search));

            // Только с низким остатком
            if (lowOnly)
                query = query.Where(p => p.Quantity <= p.MinQuantity);

            query = sort switch
            {
                "name_desc" => query.OrderByDescending(p => p.Name),
                "price" => query.OrderBy(p => p.PricePerUnit),
                "price_desc" => query.OrderByDescending(p => p.PricePerUnit),
                "qty" => query.OrderBy(p => p.Quantity),
                "qty_desc" => query.OrderByDescending(p => p.Quantity),
                _ => query.OrderBy(p => p.Name)
            };

            ViewData["Search"] = search;
            ViewData["LowOnly"] = lowOnly;
            ViewData["Sort"] = sort;
            ViewData["LowCount"] = await _context.FuelProducts.CountAsync(p => p.Quantity <= p.MinQuantity);

            return View(await query.ToListAsync());
        }

        public IActionResult Create()
        {
            return View(new FuelProduct());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Name,Unit,PricePerUnit,Quantity,MinQuantity")] FuelProduct product)
        {
            if (await _context.FuelProducts.AnyAsync(p => p.Name == product.Name))
                ModelState.AddModelError("Name", "ГСМ с таким названием уже есть");

            if (!ModelState.IsValid)
                return View(product);

            _context.Add(product);
            await _context.SaveChangesAsync();
            TempData["Success"] = "ГСМ добавлено";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var product = await _context.FuelProducts.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,Name,Unit,PricePerUnit,Quantity,MinQuantity")] FuelProduct product)
        {
            if (id != product.Id) return NotFound();

            if (await _context.FuelProducts.AnyAsync(p => p.Name == product.Name && p.Id != product.Id))
                ModelState.AddModelError("Name", "ГСМ с таким названием уже есть");

            if (!ModelState.IsValid)
                return View(product);

            _context.Update(product);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Изменения сохранены";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var product = await _context.FuelProducts
                .Include(p => p.Transactions)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.FuelProducts
                .Include(p => p.Transactions)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();

            // Нельзя удалить ГСМ, по которому есть операции
            if (product.Transactions.Any())
            {
                TempData["Error"] = "Нельзя удалить ГСМ, по которому есть операции";
                return RedirectToAction(nameof(Index));
            }

            _context.FuelProducts.Remove(product);
            await _context.SaveChangesAsync();
            TempData["Success"] = "ГСМ удалено";
            return RedirectToAction(nameof(Index));
        }
    }
}