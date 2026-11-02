using System.ComponentModel.DataAnnotations;

namespace OnlineBankingSystem.DTOs.StopPaymentRequest
{
    public class CreateStopPaymentRequestDto
    {
        [Required]
        [MaxLength(30)]
        public string ChequeNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;
    }
}