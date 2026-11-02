namespace OnlineBankingSystem.DTOs.BankAccount
{
    public class BalanceDto
    {
        public string AccountNumber { get; set; }
            = string.Empty;

        public decimal Balance { get; set; }

        public string Status { get; set; }
            = string.Empty;
    }
}