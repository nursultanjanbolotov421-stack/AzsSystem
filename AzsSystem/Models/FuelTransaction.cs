using System.ComponentModel.DataAnnotations;

namespace AzsSystem.Models
{
    public enum TransactionType
    {
        [Display(Name = "Поступление")] Income = 1,
        [Display(Name = "Расход")] Expense = 2
    }

    public class FuelTransaction
    {
        public int Id { get; set; }

        [Display(Name = "ГСМ")]
        public int FuelProductId { get; set; }
        public FuelProduct? FuelProduct { get; set; }

        [Display(Name = "Клиент")]
        public int? ClientId { get; set; }
        public Client? Client { get; set; }

        [Display(Name = "Тип операции")]
        public TransactionType Type { get; set; }

        [Range(0.01, 100000000, ErrorMessage = "Количество должно быть больше 0")]
        [Display(Name = "Количество")]
        public decimal Quantity { get; set; }

        [Range(0.01, 100000, ErrorMessage = "Цена должна быть больше 0")]
        [Display(Name = "Цена за единицу")]
        public decimal PricePerUnit { get; set; }

        [Display(Name = "Дата и время")]
        public DateTime Date { get; set; } = DateTime.Now;

        [StringLength(300)]
        [Display(Name = "Комментарий")]
        public string? Comment { get; set; }

        [Display(Name = "Сумма")]
        public decimal TotalAmount => Quantity * PricePerUnit;
    }
}