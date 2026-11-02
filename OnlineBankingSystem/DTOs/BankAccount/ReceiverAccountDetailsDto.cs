namespace OnlineBankingSystem.DTOs.BankAccount
{
    public class ReceiverAccountDetailsDto
    {
        public string AccountHolderName { get; set; } = string.Empty;
        public string MaskedAccountNumber { get; set; } = string.Empty;
        public string AccountType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}