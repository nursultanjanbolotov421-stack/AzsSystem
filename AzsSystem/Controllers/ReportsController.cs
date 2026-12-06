using System.Text;
using AzsSystem.Data;
using AzsSystem.Models;
using AzsSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AzsSystem.Controllers
{
    public class ReportsController : Controller
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        // Отчёт 1: остатки ГСМ
        public async Task<IActionResult> Fuel(bool csv = false)
        {
            var items = await _context.FuelProducts.OrderBy(p => p.Name).ToListAsync();

            if (csv)
            {
                return Csv("ostatki-gsm",
                    new[] { "Название", "Ед. изм.", "Цена", "Остаток", "Мин. остаток", "Стоимость остатка", "Состояние" },
                    items.Select(p => new[]
                    {
                        p.Name, p.Unit, p.PricePerUnit.ToString("F2"), p.Quantity.ToString("F2"),
                        p.MinQuantity.ToString("F2"), (p.Quantity * p.PricePerUnit).ToString("F2"),
                        p.Quantity <= p.MinQuantity ? "Низкий остаток" : "В норме"
                    }));
            }

            return View(items);
        }

        // Отчёт 2: операции за период
        public async Task<IActionResult> Operations(DateTime? dateFrom, DateTime? dateTo,
            TransactionType? type, int? fuelProductId, bool csv = false)
        {
            var today = DateTime.Today;
            var from = (dateFrom ?? new DateTime(today.Year, today.Month, 1)).Date;
            var to = (dateTo ?? today).Date;
            var toExclusive = to.AddDays(1);

            var query = _context.FuelTransactions
                .Include(t => t.FuelProduct)
                .Include(t => t.Client)
                .Where(t => t.Date >= from && t.Date < toExclusive);

            if (type.HasValue)
                query = query.Where(t => t.Type == type.Value);

            if (fuelProductId.HasValue)
                query = query.Where(t => t.FuelProductId == fuelProductId.Value);

            var items = await query.OrderBy(t => t.Date).ToListAsync();

            if (csv)
            {
                return Csv("operacii",
                    new[] { "Дата и время", "Операция", "ГСМ", "Количество", "Цена", "Сумма", "Клиент", "Комментарий" },
                    items.Select(t => new[]
                    {
                        t.Date.ToString("dd.MM.yyyy HH:mm"), ReportLabels.Type(t.Type),
                        t.FuelProduct?.Name ?? "", t.Quantity.ToString("F2"), t.PricePerUnit.ToString("F2"),
                        t.TotalAmount.ToString("F2"), t.Client?.FullName ?? "", t.Comment ?? ""
                    }));
            }

            var summary = items
                .GroupBy(t => t.FuelProductId)
                .Select(g => new FuelSummaryRow
                {
                    Name = g.First().FuelProduct?.Name ?? "—",
                    Unit = g.First().FuelProduct?.Unit ?? "",
                    IncomeQty = g.Where(t => t.Type == TransactionType.Income).Sum(t => t.Quantity),
                    ExpenseQty = g.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Quantity),
                    IncomeSum = g.Where(t => t.Type == TransactionType.Income).Sum(t => t.TotalAmount),
                    ExpenseSum = g.Where(t => t.Type == TransactionType.Expense).Sum(t => t.TotalAmount)
                })
                .OrderBy(r => r.Name)
                .ToList();

            return View(new OperationsReportViewModel
            {
                Items = items,
                Summary = summary,
                Fuels = await _context.FuelProducts.OrderBy(p => p.Name).ToListAsync(),
                DateFrom = from,
                DateTo = to,
                Type = type,
                FuelProductId = fuelProductId
            });
        }

        // Отчёт 3: клиенты и их активность
        public async Task<IActionResult> Clients(int? categoryId, bool csv = false)
        {
            var query = _context.Clients
                .Include(c => c.Category)
                .Include(c => c.Transactions)
                .AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(c => c.CategoryId == categoryId.Value);

            var clients = await query.OrderBy(c => c.FullName).ToListAsync();

            var rows = clients.Select(c => new ClientReportRow
            {
                Client = c,
                OperationsCount = c.Transactions.Count,
                TotalSpent = c.Transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.TotalAmount),
                LastOperation = c.Transactions.Any() ? c.Transactions.Max(t => t.Date) : null
            }).ToList();

            if (csv)
            {
                return Csv("klienty",
                    new[] { "ФИО", "Телефон", "Email", "Автомобиль", "Категория", "Дата регистрации", "Операций", "Сумма покупок", "Последняя операция" },
                    rows.Select(r => new[]
                    {
                        r.Client.FullName, r.Client.Phone, r.Client.Email ?? "", r.Client.CarNumber ?? "",
                        r.Client.Category?.Name ?? "", r.Client.RegistrationDate.ToString("dd.MM.yyyy"),
                        r.OperationsCount.ToString(), r.TotalSpent.ToString("F2"),
                        r.LastOperation?.ToString("dd.MM.yyyy HH:mm") ?? ""
                    }));
            }

            return View(new ClientsReportViewModel
            {
                Rows = rows,
                Categories = await _context.ClientCategories.OrderBy(c => c.Name).ToListAsync(),
                CategoryId = categoryId
            });
        }

        // Отчёт 4: оборудование
        public async Task<IActionResult> Equipment(EquipmentState? state, bool csv = false)
        {
            var query = _context.Equipment.AsQueryable();

            if (state.HasValue)
                query = query.Where(e => e.State == state.Value);

            var items = await query.OrderBy(e => e.Name).ToListAsync();

            if (csv)
            {
                return Csv("oborudovanie",
                    new[] { "Название", "Тип", "Инв. номер", "Состояние", "Дата установки", "Последнее обслуживание", "Информация об обслуживании" },
                    items.Select(e => new[]
                    {
                        e.Name, e.EquipmentType, e.InventoryNumber, ReportLabels.State(e.State),
                        e.InstallDate.ToString("dd.MM.yyyy"), e.LastServiceDate?.ToString("dd.MM.yyyy") ?? "",
                        e.ServiceInfo ?? ""
                    }));
            }

            ViewData["State"] = state;
            return View(items);
        }

        // Формируем CSV-файл (разделитель ; и кодировка UTF-8 с BOM, чтобы Excel правильно показал русский текст)
        private FileResult Csv(string name, string[] header, IEnumerable<string[]> rows)
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(";", header.Select(Escape)));
            foreach (var row in rows)
                sb.AppendLine(string.Join(";", row.Select(Escape)));

            var bytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
                .ToArray();

            return File(bytes, "text/csv", $"{name}-{DateTime.Now:yyyyMMdd-HHmm}.csv");
        }

        private static string Escape(string? value)
        {
            value ??= string.Empty;
            if (value.Contains(';') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }
    }
}