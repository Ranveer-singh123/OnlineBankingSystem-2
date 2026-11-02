using System.ComponentModel.DataAnnotations;

namespace OnlineBankingSystem.DTOs.BankAccount
{
    public class DepositDto
    {
        // DEPOSIT AMOUNT
        [Range( 0.01,100000000,ErrorMessage =
            "Deposit amount must be greater than zero.")]

        public decimal Amount { get; set; }
    }
}