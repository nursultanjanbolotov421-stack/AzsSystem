using System.ComponentModel.DataAnnotations;

namespace AzsSystem.Models
{
    public class FuelProduct
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название")]
        [StringLength(100)]
        [Display(Name = "Название")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите единицу измерения")]
        [StringLength(20)]
        [Display(Name = "Ед. измерения")]
        public string Unit { get; set; } = "л";

        [Range(0.01, 100000, ErrorMessage = "Цена должна быть больше 0")]
        [Display(Name = "Цена за единицу")]
        public decimal PricePerUnit { get; set; }

        [Range(0, 100000000, ErrorMessage = "Количество не может быть отрицательным")]
        [Display(Name = "Остаток")]
        public decimal Quantity { get; set; }

        [Range(0, 100000000, ErrorMessage = "Значение не может быть отрицательным")]
        [Display(Name = "Минимальный остаток")]
        public decimal MinQuantity { get; set; }

        public List<FuelTransaction> Transactions { get; set; } = new();
    }
}