using System.ComponentModel.DataAnnotations;

namespace OnlineBankingSystem.DTOs.BankAccount
{
    public class WithdrawDto
    {
        // WITHDRAWAL AMOUNT
        [Range( 0.01,100000000,ErrorMessage = 
              "Withdrawal amount must be greater than zero.")]

        public decimal Amount { get; set; }
    }
}