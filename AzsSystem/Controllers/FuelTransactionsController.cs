using AzsSystem.Data;
using AzsSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AzsSystem.Controllers
{
    public class FuelTransactionsController : Controller
    {
        private readonly AppDbContext _context;
        private const int PageSize = 15;

        public FuelTransactionsController(AppDbContext context)
        {
            _context = context;
        }

        // Список операций с фильтрами и страницами
        public async Task<IActionResult> Index(int? fuelProductId, TransactionType? type,
            DateTime? dateFrom, DateTime? dateTo, int page = 1)
        {
            var query = _context.FuelTransactions
                .Include(t => t.FuelProduct)
                .Include(t => t.Client)
                .AsQueryable();

            if (fuelProductId.HasValue)
                query = query.Where(t => t.FuelProductId == fuelProductId.Value);

            if (type.HasValue)
                query = query.Where(t => t.Type == type.Value);

            if (dateFrom.HasValue)
                query = query.Where(t => t.Date >= dateFrom.Value.Date);

            if (dateTo.HasValue)
                query = query.Where(t => t.Date < dateTo.Value.Date.AddDays(1));

            var total = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
            if (page < 1) page = 1;
            if (page > totalPages) page = totalPages;

            // Суммы по текущему фильтру
            var incomeSum = await query.Where(t => t.Type == TransactionType.Income)
                .SumAsync(t => t.Quantity * t.PricePerUnit);
            var expenseSum = await query.Where(t => t.Type == TransactionType.Expense)
                .SumAsync(t => t.Quantity * t.PricePerUnit);

            var items = await query
                .OrderByDescending(t => t.Date).ThenByDescending(t => t.Id)
                .Skip((page - 1) * PageSize).Take(PageSize)
                .ToListAsync();

            var fuels = await _context.FuelProducts.OrderBy(p => p.Name).ToListAsync();
            ViewBag.Fuels = new SelectList(fuels, "Id", "Name", fuelProductId);

            ViewData["FuelProductId"] = fuelProductId;
            ViewData["Type"] = type;
            ViewData["DateFrom"] = dateFrom;
            ViewData["DateTo"] = dateTo;
            ViewData["Page"] = page;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            ViewData["IncomeSum"] = incomeSum;
            ViewData["ExpenseSum"] = expenseSum;

            return View(items);
        }

        // Заполняем списки для формы
        private async Task LoadLists(int? clientId = null)
        {
            ViewBag.Fuels = await _context.FuelProducts.OrderBy(p => p.Name).ToListAsync();
            var clients = await _context.Clients.OrderBy(c => c.FullName).ToListAsync();
            ViewBag.Clients = new SelectList(clients, "Id", "FullName", clientId);
        }

        // Форма новой операции
        public async Task<IActionResult> Create(int? fuelProductId, TransactionType? type)
        {
            await LoadLists();
            return View(new FuelTransaction
            {
                FuelProductId = fuelProductId ?? 0,
                Type = type ?? TransactionType.Income,
                Date = DateTime.Now
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("FuelProductId,ClientId,Type,Quantity,PricePerUnit,Date,Comment")] FuelTransaction transaction)
        {
            var product = await _context.FuelProducts.FindAsync(transaction.FuelProductId);

            if (product == null)
                ModelState.AddModelError("FuelProductId", "Выберите ГСМ");

            if (!Enum.IsDefined(typeof(TransactionType), transaction.Type))
                ModelState.AddModelError("Type", "Выберите тип операции");

            if (product != null && transaction.Type == TransactionType.Expense
                && transaction.Quantity > product.Quantity)
            {
                ModelState.AddModelError("Quantity",
                    $"Недостаточно топлива. Остаток: {product.Quantity:N2} {product.Unit}");
            }

            if (transaction.ClientId.HasValue &&
                !await _context.Clients.AnyAsync(c => c.Id == transaction.ClientId.Value))
            {
                ModelState.AddModelError("ClientId", "Клиент не найден");
            }

            if (transaction.Date > DateTime.Now.AddMinutes(5))
                ModelState.AddModelError("Date", "Дата не может быть в будущем");

            if (!ModelState.IsValid)
            {
                await LoadLists(transaction.ClientId);
                return View(transaction);
            }

            // Меняем остаток вместе с сохранением операции
            if (transaction.Type == TransactionType.Income)
                product!.Quantity += transaction.Quantity;
            else
                product!.Quantity -= transaction.Quantity;

            _context.Add(transaction);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Операция сохранена, остаток обновлён";
            return RedirectToAction(nameof(Index));
        }
    }
}