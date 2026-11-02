using System.ComponentModel.DataAnnotations;

namespace OnlineBankingSystem.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        public string? Phone { get; set; }

        public string? Address { get; set; }
    }
}