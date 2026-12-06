using AzsSystem.Data;
using AzsSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AzsSystem.Controllers
{
    public class ClientsController : Controller
    {
        private readonly AppDbContext _context;

        public ClientsController(AppDbContext context)
        {
            _context = context;
        }

        // Заполняем выпадающий список категорий
        private async Task LoadCategories(int? selectedId = null)
        {
            var categories = await _context.ClientCategories.OrderBy(c => c.Name).ToListAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedId);
        }

        // Список клиентов с поиском, фильтром и сортировкой
        public async Task<IActionResult> Index(string? search, int? categoryId, string? sort)
        {
            var query = _context.Clients.Include(c => c.Category).AsQueryable();

            // Поиск по ФИО, телефону и номеру автомобиля
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.FullName.Contains(search) ||
                                         c.Phone.Contains(search) ||
                                         (c.CarNumber != null && c.CarNumber.Contains(search)));
            }

            // Фильтр по категории
            if (categoryId.HasValue)
            {
                query = query.Where(c => c.CategoryId == categoryId.Value);
            }

            // Сортировка
            query = sort switch
            {
                "name_desc" => query.OrderByDescending(c => c.FullName),
                "date" => query.OrderBy(c => c.RegistrationDate),
                "date_desc" => query.OrderByDescending(c => c.RegistrationDate),
                _ => query.OrderBy(c => c.FullName)
            };

            await LoadCategories(categoryId);
            ViewData["Search"] = search;
            ViewData["Sort"] = sort;
            ViewData["CategoryId"] = categoryId;

            return View(await query.ToListAsync());
        }

        // Подробная информация
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var client = await _context.Clients
                .Include(c => c.Category)
                .Include(c => c.Transactions)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (client == null) return NotFound();
            return View(client);
        }

        // Форма добавления
        public async Task<IActionResult> Create()
        {
            await LoadCategories();
            return View(new Client());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("FullName,Phone,Email,CarNumber,CategoryId,RegistrationDate")] Client client)
        {
            if (await _context.Clients.AnyAsync(c => c.Phone == client.Phone))
                ModelState.AddModelError("Phone", "Клиент с таким телефоном уже есть");

            if (!await _context.ClientCategories.AnyAsync(c => c.Id == client.CategoryId))
                ModelState.AddModelError("CategoryId", "Выберите категорию");

            if (!ModelState.IsValid)
            {
                await LoadCategories(client.CategoryId);
                return View(client);
            }

            _context.Add(client);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Клиент добавлен";
            return RedirectToAction(nameof(Index));
        }

        // Форма редактирования
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var client = await _context.Clients.FindAsync(id);
            if (client == null) return NotFound();
            await LoadCategories(client.CategoryId);
            return View(client);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,FullName,Phone,Email,CarNumber,CategoryId,RegistrationDate")] Client client)
        {
            if (id != client.Id) return NotFound();

            if (await _context.Clients.AnyAsync(c => c.Phone == client.Phone && c.Id != client.Id))
                ModelState.AddModelError("Phone", "Клиент с таким телефоном уже есть");

            if (!await _context.ClientCategories.AnyAsync(c => c.Id == client.CategoryId))
                ModelState.AddModelError("CategoryId", "Выберите категорию");

            if (!ModelState.IsValid)
            {
                await LoadCategories(client.CategoryId);
                return View(client);
            }

            _context.Update(client);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Изменения сохранены";
            return RedirectToAction(nameof(Index));
        }

        // Страница подтверждения удаления (только администратор)
        [Authorize(Roles = Roles.Administrator)]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var client = await _context.Clients
                .Include(c => c.Category)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (client == null) return NotFound();
            return View(client);
        }

        [Authorize(Roles = Roles.Administrator)]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client != null)
            {
                _context.Clients.Remove(client);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Клиент удалён";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}