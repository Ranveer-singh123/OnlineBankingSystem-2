using System.ComponentModel.DataAnnotations;

namespace OnlineBankingSystem.Models
{
    public class ApplicationUser
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Role { get; set; } 
            = "Customer";

        public int FailedLoginAttempts { get; set; }

        public DateTime? LockoutEnd { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } 
            = DateTime.UtcNow;

        // ============================================
        // CUSTOMER ADDRESS
        // ============================================
        [MaxLength(500)]
        public string? Address { get; set; }


        // =========================================================
        // BANK ACCOUNTS
        // =========================================================

        public ICollection<BankAccount> BankAccounts { get; set; }
            = new List<BankAccount>();
    }

 }