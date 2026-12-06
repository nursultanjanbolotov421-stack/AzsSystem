using System.ComponentModel.DataAnnotations;

namespace AzsSystem.Models
{
    public static class Roles
    {
        public const string Administrator = "Administrator";
        public const string Operator = "Operator";

        public static string Display(string role) =>
            role == Administrator ? "Администратор" : "Оператор";
    }

    public class AppUser
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string UserName { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string FullName { get; set; } = string.Empty;

        // Хранится хэш пароля, а не сам пароль
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string Role { get; set; } = Roles.Operator;

        public bool IsActive { get; set; } = true;
    }
}