using System.ComponentModel.DataAnnotations;

namespace OnlineBankingSystem.DTOs.Authentication
{
    public class LoginDto
    {
        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}