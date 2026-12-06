using System.Diagnostics;
using AzsSystem.Data;
using AzsSystem.Models;
using AzsSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AzsSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var fuels = await _context.FuelProducts.OrderBy(p => p.Name).ToListAsync();

            // Операции за последние 7 дней (включая сегодня)
            var from = DateTime.Today.AddDays(-6);
            var weekTransactions = await _context.FuelTransactions
                .Where(t => t.Date >= from)
                .ToListAsync();
            var days = Enumerable.Range(0, 7).Select(i => from.AddDays(i)).ToList();

            var model = new DashboardViewModel
            {
                ClientsCount = await _context.Clients.CountAsync(),
                CategoriesCount = await _context.ClientCategories.CountAsync(),
                FuelProductsCount = fuels.Count,
                TotalFuel = fuels.Sum(p => p.Quantity),
                EmployeesCount = await _context.Employees.CountAsync(),
                WorkingEmployeesCount = await _context.Employees
                    .CountAsync(e => e.Status == EmployeeStatus.Working),
                EquipmentCount = await _context.Equipment.CountAsync(),
                EquipmentProblemCount = await _context.Equipment.CountAsync(e =>
                    e.State == EquipmentState.NeedsService || e.State == EquipmentState.Broken),

                LowStock = fuels.Where(p => p.Quantity <= p.MinQuantity).ToList(),

                RecentTransactions = await _context.FuelTransactions
                    .Include(t => t.FuelProduct)
                    .Include(t => t.Client)
                    .OrderByDescending(t => t.Date).ThenByDescending(t => t.Id)
                    .Take(8)
                    .ToListAsync(),

                FuelNames = fuels.Select(p => p.Name).ToList(),
                FuelQuantities = fuels.Select(p => p.Quantity).ToList(),

                DayLabels = days.Select(d => d.ToString("dd.MM")).ToList(),
                IncomeByDay = days.Select(d => weekTransactions
                    .Where(t => t.Date.Date == d && t.Type == TransactionType.Income)
                    .Sum(t => t.Quantity)).ToList(),
                ExpenseByDay = days.Select(d => weekTransactions
                    .Where(t => t.Date.Date == d && t.Type == TransactionType.Expense)
                    .Sum(t => t.Quantity)).ToList()
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // Страница для 404 и других кодов
        [AllowAnonymous]
        public IActionResult Status(int code)
        {
            ViewData["Code"] = code;
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}