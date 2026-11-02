
namespace OnlineBankingSystem.Models
{
    // Admin dashboard par bank account ki details show karne ke liye
    public class AdminBankAccountViewModel
    {
        public int Id { get; set; }

        public string AccountNumber { get; set; } = string.Empty;

        public string AccountType { get; set; } = string.Empty;

        public decimal Balance { get; set; }

        public int ApplicationUserId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
    }
}

