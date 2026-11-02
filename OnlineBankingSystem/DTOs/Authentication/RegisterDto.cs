using System.ComponentModel.DataAnnotations;

namespace OnlineBankingSystem.DTOs.Authentication
{
    public class RegisterDto
    {
        [Required]
        [StringLength(50, MinimumLength = 4)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 8)]
        public string Password { get; set; } = string.Empty;
    }
}