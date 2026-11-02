namespace OnlineBankingSystem.DTOs.BankAccount
{
    public class TransactionResponseDto
    {
        // ACCOUNT INFORMATION
        public string AccountNumber { get; set; }
            = string.Empty;

        // TRANSACTION TYPE
        public string TransactionType { get; set; }
            = string.Empty;

        // TRANSACTION AMOUNT
        public decimal Amount { get; set; }

        // UPDATED BALANCE
        public decimal Balance { get; set; }

        // TRANSACTION DATE
        public DateTime TransactionDate { get; set; }
    }
}