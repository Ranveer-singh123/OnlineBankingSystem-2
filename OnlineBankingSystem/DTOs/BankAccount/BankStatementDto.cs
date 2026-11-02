namespace OnlineBankingSystem.DTOs.BankAccount
{
    public class BankStatementDto
    {
        // ============================================
        // ACCOUNT INFORMATION
        // ============================================
        public string AccountNumber { get; set; } = string.Empty;

        public string AccountType { get; set; } = string.Empty;


        // ============================================
        // STATEMENT PERIOD
        // ============================================
        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }


        // ============================================
        // BALANCE INFORMATION
        // ============================================
        public decimal OpeningBalance { get; set; }

        public decimal ClosingBalance { get; set; }


        // ============================================
        // TOTAL DEPOSITS
        // ============================================
        public decimal TotalDeposits { get; set; }


        // ============================================
        // TOTAL WITHDRAWALS
        // ============================================
        public decimal TotalWithdrawals { get; set; }


        // ============================================
        // TRANSACTIONS
        // ============================================
        public List<StatementTransactionDto> Transactions { get; set; }
            = new List<StatementTransactionDto>();
    }
}