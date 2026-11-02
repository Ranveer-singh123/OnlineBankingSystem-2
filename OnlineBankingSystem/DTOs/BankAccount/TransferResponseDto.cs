namespace OnlineBankingSystem.DTOs.BankAccount
{
    public class TransferResponseDto
    {
        // ============================================
        // SENDER ACCOUNT
        // ============================================
        public string SenderAccountNumber { get; set; } = string.Empty;


        // ============================================
        // RECEIVER ACCOUNT
        // ============================================
        public string ReceiverAccountNumber { get; set; } = string.Empty;


        // ============================================
        // TRANSFER AMOUNT
        // ============================================
        public decimal Amount { get; set; }


        // ============================================
        // SENDER BALANCE AFTER TRANSFER
        // ============================================
        public decimal SenderBalance { get; set; }


        // ============================================
        // RECEIVER BALANCE AFTER TRANSFER
        // ============================================
        public decimal ReceiverBalance { get; set; }


        // ============================================
        // TRANSACTION DATE
        // ============================================
        public DateTime TransactionDate { get; set; }
    }
}