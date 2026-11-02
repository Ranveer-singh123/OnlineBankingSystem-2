using System.ComponentModel.DataAnnotations;

namespace OnlineBankingSystem.DTOs.BankAccount
{
    public class TransferDto
    {
        // ============================================
        // RECEIVER ACCOUNT NUMBER
        // ============================================
        [Required]
        public string ReceiverAccountNumber { get; set; } = string.Empty;


        // ============================================
        // TRANSFER AMOUNT
        // ============================================
        [Range(
            0.01,
            100000000,
            ErrorMessage = "Transfer amount must be greater than zero."
        )]
        public decimal Amount { get; set; }
    }
}