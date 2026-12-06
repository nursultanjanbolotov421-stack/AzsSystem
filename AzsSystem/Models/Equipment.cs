using System.ComponentModel.DataAnnotations;

namespace AzsSystem.Models
{
    public enum EquipmentState
    {
        [Display(Name = "Исправно")] Working = 1,
        [Display(Name = "Требует обслуживания")] NeedsService = 2,
        [Display(Name = "Неисправно")] Broken = 3,
        [Display(Name = "Списано")] WrittenOff = 4
    }

    public class Equipment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название")]
        [StringLength(100)]
        [Display(Name = "Название")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите тип оборудования")]
        [StringLength(100)]
        [Display(Name = "Тип оборудования")]
        public string EquipmentType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите инвентарный номер")]
        [StringLength(50)]
        [Display(Name = "Инвентарный номер")]
        public string InventoryNumber { get; set; } = string.Empty;

        [Display(Name = "Состояние")]
        public EquipmentState State { get; set; } = EquipmentState.Working;

        [DataType(DataType.Date)]
        [Display(Name = "Дата установки")]
        public DateTime InstallDate { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Последнее обслуживание")]
        public DateTime? LastServiceDate { get; set; }

        [StringLength(500)]
        [Display(Name = "Информация об обслуживании")]
        public string? ServiceInfo { get; set; }
    }
}