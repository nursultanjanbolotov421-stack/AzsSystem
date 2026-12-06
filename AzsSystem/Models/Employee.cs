using System.ComponentModel.DataAnnotations;

namespace AzsSystem.Models
{
    public enum EmployeeStatus
    {
        [Display(Name = "Работает")] Working = 1,
        [Display(Name = "В отпуске")] OnVacation = 2,
        [Display(Name = "Уволен")] Dismissed = 3
    }

    public class Employee
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите ФИО")]
        [StringLength(150)]
        [Display(Name = "ФИО")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите должность")]
        [StringLength(100)]
        [Display(Name = "Должность")]
        public string Position { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите телефон")]
        [StringLength(30)]
        [Phone(ErrorMessage = "Некорректный номер телефона")]
        [Display(Name = "Телефон")]
        public string Phone { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Дата приёма")]
        public DateTime HireDate { get; set; } = DateTime.Today;

        [Display(Name = "Статус")]
        public EmployeeStatus Status { get; set; } = EmployeeStatus.Working;
    }
}