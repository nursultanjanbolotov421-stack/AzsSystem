using AzsSystem.Models;

namespace AzsSystem.ViewModels
{
    // Русские названия для статусов в отчётах
    public static class ReportLabels
    {
        public static string Type(TransactionType t) =>
            t == TransactionType.Income ? "Поступление" : "Расход";

        public static string State(EquipmentState s) => s switch
        {
            EquipmentState.Working => "Исправно",
            EquipmentState.NeedsService => "Требует обслуживания",
            EquipmentState.Broken => "Неисправно",
            EquipmentState.WrittenOff => "Списано",
            _ => "—"
        };
    }

    public class FuelSummaryRow
    {
        public string Name { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal IncomeQty { get; set; }
        public decimal ExpenseQty { get; set; }
        public decimal IncomeSum { get; set; }
        public decimal ExpenseSum { get; set; }
    }

    public class OperationsReportViewModel
    {
        public List<FuelTransaction> Items { get; set; } = new();
        public List<FuelSummaryRow> Summary { get; set; } = new();
        public List<FuelProduct> Fuels { get; set; } = new();
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public TransactionType? Type { get; set; }
        public int? FuelProductId { get; set; }
    }

    public class ClientReportRow
    {
        public Client Client { get; set; } = null!;
        public int OperationsCount { get; set; }
        public decimal TotalSpent { get; set; }
        public DateTime? LastOperation { get; set; }
    }

    public class ClientsReportViewModel
    {
        public List<ClientReportRow> Rows { get; set; } = new();
        public List<ClientCategory> Categories { get; set; } = new();
        public int? CategoryId { get; set; }
    }
}