using System.ComponentModel.DataAnnotations;

namespace OnlineBankingSystem.DTOs.BankAccount
{
    public class CreateBankAccountDto
    {
        // =========================================================
        // ACCOUNT TYPE
        // =========================================================

        [Required]
        public string AccountType { get; set; } = "Savings";


        // =========================================================
        // INITIAL BALANCE
        // =========================================================

        [Range(0, 100000000)]
        public decimal InitialBalance { get; set; }
    }
}