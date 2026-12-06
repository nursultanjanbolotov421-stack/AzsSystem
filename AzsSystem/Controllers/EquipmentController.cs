using AzsSystem.Data;
using AzsSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AzsSystem.Controllers
{
    [Authorize(Roles = Roles.Administrator)]
    public class EquipmentController : Controller
    {
        private readonly AppDbContext _context;

        public EquipmentController(AppDbContext context)
        {
            _context = context;
        }

        // Список оборудования с поиском, фильтром по состоянию и сортировкой
        public async Task<IActionResult> Index(string? search, EquipmentState? state, string? sort)
        {
            var query = _context.Equipment.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e => e.Name.Contains(search) ||
                                         e.EquipmentType.Contains(search) ||
                                         e.InventoryNumber.Contains(search));
            }

            if (state.HasValue)
                query = query.Where(e => e.State == state.Value);

            query = sort switch
            {
                "name_desc" => query.OrderByDescending(e => e.Name),
                "type" => query.OrderBy(e => e.EquipmentType).ThenBy(e => e.Name),
                "install" => query.OrderBy(e => e.InstallDate),
                "install_desc" => query.OrderByDescending(e => e.InstallDate),
                "service" => query.OrderBy(e => e.LastServiceDate),
                _ => query.OrderBy(e => e.Name)
            };

            ViewData["Search"] = search;
            ViewData["State"] = state;
            ViewData["Sort"] = sort;

            return View(await query.ToListAsync());
        }

        // Подробная информация
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Equipment.FirstOrDefaultAsync(e => e.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Create()
        {
            return View(new Equipment());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Name,EquipmentType,InventoryNumber,State,InstallDate,LastServiceDate,ServiceInfo")] Equipment item)
        {
            await ValidateItem(item);

            if (!ModelState.IsValid)
                return View(item);

            _context.Add(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Оборудование добавлено";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Equipment.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,Name,EquipmentType,InventoryNumber,State,InstallDate,LastServiceDate,ServiceInfo")] Equipment item)
        {
            if (id != item.Id) return NotFound();

            await ValidateItem(item);

            if (!ModelState.IsValid)
                return View(item);

            _context.Update(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Изменения сохранены";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Equipment.FirstOrDefaultAsync(e => e.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Equipment.FindAsync(id);
            if (item != null)
            {
                _context.Equipment.Remove(item);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Оборудование удалено";
            }
            return RedirectToAction(nameof(Index));
        }

        // Общие проверки для добавления и редактирования
        private async Task ValidateItem(Equipment item)
        {
            if (await _context.Equipment.AnyAsync(e => e.InventoryNumber == item.InventoryNumber && e.Id != item.Id))
                ModelState.AddModelError("InventoryNumber", "Оборудование с таким инвентарным номером уже есть");

            if (!Enum.IsDefined(typeof(EquipmentState), item.State))
                ModelState.AddModelError("State", "Выберите состояние");

            if (item.InstallDate > DateTime.Today)
                ModelState.AddModelError("InstallDate", "Дата установки не может быть в будущем");

            if (item.LastServiceDate.HasValue)
            {
                if (item.LastServiceDate.Value > DateTime.Today)
                    ModelState.AddModelError("LastServiceDate", "Дата обслуживания не может быть в будущем");
                else if (item.LastServiceDate.Value < item.InstallDate)
                    ModelState.AddModelError("LastServiceDate", "Обслуживание не может быть раньше установки");
            }
        }
    }
}