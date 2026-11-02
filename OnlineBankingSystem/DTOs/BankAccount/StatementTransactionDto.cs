namespace OnlineBankingSystem.DTOs.BankAccount
{
    public class StatementTransactionDto
    {
        // ============================================
        // TRANSACTION ID
        // ============================================
        public int TransactionId { get; set; }


        // ============================================
        // TRANSACTION TYPE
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