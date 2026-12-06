using AzsSystem.Data;
using AzsSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AzsSystem.Controllers
{
    [Authorize(Roles = Roles.Administrator)]
    public class ClientCategoriesController : Controller
    {
        private readonly AppDbContext _context;

        public ClientCategoriesController(AppDbContext context)
        {
            _context = context;
        }

        // Список категорий с поиском
        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.ClientCategories.Include(c => c.Clients).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.Name.Contains(search) ||
                                         (c.Description != null && c.Description.Contains(search)));
            }

            ViewData["Search"] = search;
            return View(await query.OrderBy(c => c.Name).ToListAsync());
        }

        // Форма добавления
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description")] ClientCategory category)
        {
            if (await _context.ClientCategories.AnyAsync(c => c.Name == category.Name))
                ModelState.AddModelError("Name", "Категория с таким названием уже есть");

            if (!ModelState.IsValid)
                return View(category);

            _context.Add(category);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Категория добавлена";
            return RedirectToAction(nameof(Index));
        }

        // Форма редактирования
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var category = await _context.ClientCategories.FindAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description")] ClientCategory category)
        {
            if (id != category.Id) return NotFound();

            if (await _context.ClientCategories.AnyAsync(c => c.Name == category.Name && c.Id != category.Id))
                ModelState.AddModelError("Name", "Категория с таким названием уже есть");

            if (!ModelState.IsValid)
                return View(category);

            _context.Update(category);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Изменения сохранены";
            return RedirectToAction(nameof(Index));
        }

        // Страница подтверждения удаления
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var category = await _context.ClientCategories
                .Include(c => c.Clients)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.ClientCategories
                .Include(c => c.Clients)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (category == null) return NotFound();

            // Нельзя удалить категорию, в которой есть клиенты
            if (category.Clients.Any())
            {
                TempData["Error"] = "Нельзя удалить категорию, в которой есть клиенты";
                return RedirectToAction(nameof(Index));
            }

            _context.ClientCategories.Remove(category);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Категория удалена";
            return RedirectToAction(nameof(Index));
        }
    }
}