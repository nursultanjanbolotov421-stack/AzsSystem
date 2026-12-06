using AzsSystem.Data;
using AzsSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AzsSystem.Controllers
{
    [Authorize(Roles = Roles.Administrator)]
    public class EmployeesController : Controller
    {
        private readonly AppDbContext _context;

        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        // Список сотрудников с поиском, фильтром по статусу и сортировкой
        public async Task<IActionResult> Index(string? search, EmployeeStatus? status, string? sort)
        {
            var query = _context.Employees.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e => e.FullName.Contains(search) ||
                                         e.Position.Contains(search) ||
                                         e.Phone.Contains(search));
            }

            if (status.HasValue)
                query = query.Where(e => e.Status == status.Value);

            query = sort switch
            {
                "name_desc" => query.OrderByDescending(e => e.FullName),
                "position" => query.OrderBy(e => e.Position).ThenBy(e => e.FullName),
                "date" => query.OrderBy(e => e.HireDate),
                "date_desc" => query.OrderByDescending(e => e.HireDate),
                _ => query.OrderBy(e => e.FullName)
            };

            ViewData["Search"] = search;
            ViewData["Status"] = status;
            ViewData["Sort"] = sort;

            return View(await query.ToListAsync());
        }

        public IActionResult Create()
        {
            return View(new Employee());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("FullName,Position,Phone,HireDate,Status")] Employee employee)
        {
            if (await _context.Employees.AnyAsync(e => e.Phone == employee.Phone))
                ModelState.AddModelError("Phone", "Сотрудник с таким телефоном уже есть");

            if (employee.HireDate > DateTime.Today)
                ModelState.AddModelError("HireDate", "Дата приёма не может быть в будущем");

            if (!Enum.IsDefined(typeof(EmployeeStatus), employee.Status))
                ModelState.AddModelError("Status", "Выберите статус");

            if (!ModelState.IsValid)
                return View(employee);

            _context.Add(employee);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Сотрудник добавлен";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,FullName,Position,Phone,HireDate,Status")] Employee employee)
        {
            if (id != employee.Id) return NotFound();

            if (await _context.Employees.AnyAsync(e => e.Phone == employee.Phone && e.Id != employee.Id))
                ModelState.AddModelError("Phone", "Сотрудник с таким телефоном уже есть");

            if (employee.HireDate > DateTime.Today)
                ModelState.AddModelError("HireDate", "Дата приёма не может быть в будущем");

            if (!Enum.IsDefined(typeof(EmployeeStatus), employee.Status))
                ModelState.AddModelError("Status", "Выберите статус");

            if (!ModelState.IsValid)
                return View(employee);

            _context.Update(employee);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Изменения сохранены";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Сотрудник удалён";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}