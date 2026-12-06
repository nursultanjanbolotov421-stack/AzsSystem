using AzsSystem.Models;

namespace AzsSystem.ViewModels
{
    // Все данные, которые нужны главной странице
    public class DashboardViewModel
    {
        public int ClientsCount { get; set; }
        public int CategoriesCount { get; set; }
        public int FuelProductsCount { get; set; }
        public decimal TotalFuel { get; set; }
        public int EmployeesCount { get; set; }
        public int WorkingEmployeesCount { get; set; }
        public int EquipmentCount { get; set; }
        public int EquipmentProblemCount { get; set; }

        public List<FuelProduct> LowStock { get; set; } = new();
        public List<FuelTransaction> RecentTransactions { get; set; } = new();

        // Данные для графика остатков
        public List<string> FuelNames { get; set; } = new();
        public List<decimal> FuelQuantities { get; set; } = new();

        // Данные для графика операций за 7 дней
        public List<string> DayLabels { get; set; } = new();
        public List<decimal> IncomeByDay { get; set; } = new();
        public List<decimal> ExpenseByDay { get; set; } = new();
    }
}