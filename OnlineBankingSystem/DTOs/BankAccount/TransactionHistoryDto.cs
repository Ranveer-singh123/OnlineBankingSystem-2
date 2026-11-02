namespace OnlineBankingSystem.DTOs.BankAccount
{
    public class TransactionHistoryDto
    {
        // ============================================
        // TRANSACTION ID
        // ============================================
        public int TransactionId { get; set; }


        // ============================================
        // ACCOUNT NUMBER
        // ============================================
        public string AccountNumber { get; set; } = string.Empty;


        // ============================================
        // TRANSACTION TYPE
        // Deposit / Withdrawal
        // ============================================
        public string TransactionType { get; set; } = string.Empty;


        // ============================================
        // TRANSACTION AMOUNT
        // ============================================
        public decimal Amount { get; set; }


        // ============================================
        // BALANCE AFTER TRANSACTION
        // ============================================
        public decimal BalanceAfterTransaction { get; set; }


        // ============================================
        // TRANSACTION DATE
        // ============================================
        public DateTime TransactionDate { get; set; }
    }
}