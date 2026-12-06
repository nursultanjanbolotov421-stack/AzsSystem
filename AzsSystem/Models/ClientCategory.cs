using System.ComponentModel.DataAnnotations;

namespace AzsSystem.Models
{
    public class ClientCategory
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название категории")]
        [StringLength(100)]
        [Display(Name = "Название")]
        public string Name { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Описание")]
        public string? Description { get; set; }

        public List<Client> Clients { get; set; } = new();
    }
}