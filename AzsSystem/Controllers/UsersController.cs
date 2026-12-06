using System.Security.Claims;
using AzsSystem.Data;
using AzsSystem.Models;
using AzsSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AzsSystem.Controllers
{
    [Authorize(Roles = Roles.Administrator)]
    public class UsersController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<AppUser> _hasher;

        public UsersController(AppDbContext context, IPasswordHasher<AppUser> hasher)
        {
            _context = context;
            _hasher = hasher;
        }

        private int CurrentUserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

        private static bool IsValidRole(string? role) =>
            role == Roles.Administrator || role == Roles.Operator;

        public async Task<IActionResult> Index()
        {
            ViewData["CurrentUserId"] = CurrentUserId;
            return View(await _context.AppUsers.OrderBy(u => u.UserName).ToListAsync());
        }

        public IActionResult Create()
        {
            return View(new UserFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserFormViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Password))
                ModelState.AddModelError("Password", "Введите пароль");

            if (await _context.AppUsers.AnyAsync(u => u.UserName == model.UserName))
                ModelState.AddModelError("UserName", "Пользователь с таким логином уже есть");

            if (!IsValidRole(model.Role))
                ModelState.AddModelError("Role", "Выберите роль");

            if (!ModelState.IsValid)
                return View(model);

            var user = new AppUser
            {
                UserName = model.UserName,
                FullName = model.FullName,
                Role = model.Role,
                IsActive = model.IsActive
            };
            user.PasswordHash = _hasher.HashPassword(user, model.Password!);

            _context.Add(user);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Пользователь добавлен";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var user = await _context.AppUsers.FindAsync(id);
            if (user == null) return NotFound();

            return View(new UserFormViewModel
            {
                Id = user.Id,
                UserName = user.UserName,
                FullName = user.FullName,
                Role = user.Role,
                IsActive = user.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserFormViewModel model)
        {
            if (id != model.Id) return NotFound();
            var user = await _context.AppUsers.FindAsync(id);
            if (user == null) return NotFound();

            // Логин не меняется, берём его из базы
            model.UserName = user.UserName;
            ModelState.Remove(nameof(model.UserName));

            if (!IsValidRole(model.Role))
                ModelState.AddModelError("Role", "Выберите роль");

            // Защита от блокировки самого себя
            if (id == CurrentUserId && (!model.IsActive || model.Role != Roles.Administrator))
                ModelState.AddModelError(string.Empty, "Нельзя отключить себя или снять с себя права администратора");

            if (!ModelState.IsValid)
                return View(model);

            user.FullName = model.FullName;
            user.Role = model.Role;
            user.IsActive = model.IsActive;

            // Пароль меняем только если его ввели
            if (!string.IsNullOrEmpty(model.Password))
                user.PasswordHash = _hasher.HashPassword(user, model.Password);

            await _context.SaveChangesAsync();
            TempData["Success"] = "Изменения сохранены";
            return RedirectToAction(nameof(Index));
        }
    }
}