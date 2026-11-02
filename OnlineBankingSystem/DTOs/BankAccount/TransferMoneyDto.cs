using System.ComponentModel.DataAnnotations;

namespace OnlineBankingSystem.DTOs.BankAccount
{
    public class TransferMoneyDto
    {
        [Required]
        public string FromAccountNumber { get; set; } = string.Empty;

        [Required]
        public string ToAccountNumber { get; set; } = string.Empty;
        [Range(0.01, 100000000,ErrorMessage = 
            "Transfer amount must be greater than zero.")]
        public decimal Amount { get; set; }
    }
}