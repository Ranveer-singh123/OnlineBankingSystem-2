namespace OnlineBankingSystem.DTOs.StopPaymentRequest
{
    public class StopPaymentRequestDto
    {
        public int Id { get; set; }

        public string AccountNumber { get; set; } = string.Empty;

        public string ChequeNumber { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime RequestDate { get; set; }
    }
}