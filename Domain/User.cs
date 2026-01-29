using System.ComponentModel.DataAnnotations;

namespace SenswiseCase1.Domain
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; } = null!;

        [Required]
        public string Soyad { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        public string? Adres { get; set; }
    }
}
