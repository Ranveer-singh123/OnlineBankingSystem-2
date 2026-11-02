using System.ComponentModel.DataAnnotations;

namespace OnlineBankingSystem.Models
{
    public class BankTransaction
    {
        // ============================================
        // TRANSACTION ID
        // ============================================
        [Key]
        public int Id { get; set; }


        // ============================================
        // BANK ACCOUNT RELATIONSHIP
        // ============================================
        public int BankAccountId { get; set; }

        public BankAccount? BankAccount { get; set; }


        // ============================================
        // TRANSACTION TYPE
        // Example: Deposit / Withdrawal
        // ============================================
        [Required]
        [MaxLength(20)]
        public string TransactionType { get; set; } = string.Empty;


        // ============================================
        // TRANSACTION AMOUNT
        // ============================================
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }


        // ============================================
        // BALANCE AFTER TRANSACTION
        // ============================================
        public decimal BalanceAfterTransaction { get; set; }


        // ============================================
        // TRANSACTION DATE
        // ============================================
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
    }
}
