using System.ComponentModel.DataAnnotations;

namespace OnlineBankingSystem.DTOs
{
    public class CreateCustomerDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string? Phone { get; set; }

        public string? Address { get; set; }
    }
}