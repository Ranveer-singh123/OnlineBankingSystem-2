namespace OnlineBankingSystem.DTOs.BankAccount
{
    public class BankAccountDto
    {
        public int Id { get; set; }

        public string AccountNumber { get; set; }
            = string.Empty;

        public string AccountType { get; set; }
            = string.Empty;

        public decimal Balance { get; set; }

        public string Status { get; set; }
            = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}