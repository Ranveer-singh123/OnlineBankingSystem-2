// =========================================================
// STOP PAYMENT REQUEST MODEL
// This model stores customer stop-payment requests.
// =========================================================

using System.ComponentModel.DataAnnotations;

namespace OnlineBankingSystem.Models
{
    public class StopPaymentRequest
    {
        // =====================================================
        // REQUEST ID
        // =====================================================
        [Key]
        public int Id { get; set; }


        // =====================================================
        // BANK ACCOUNT RELATIONSHIP
        // =====================================================
        public int BankAccountId { get; set; }

        public BankAccount? BankAccount { get; set; }


        // =====================================================
        // CHEQUE NUMBER
        // The cheque number customer wants to stop
        // =====================================================
        [Required]
        [MaxLength(30)]
        public string ChequeNumber { get; set; } = string.Empty;


        // =====================================================
        // REASON
        // Why customer wants to stop the cheque
        // =====================================================
        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;


        // =====================================================
        // REQUEST STATUS
        // Pending / Approved / Rejected
        // =====================================================
        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Pending";


        // =====================================================
        // REQUEST DATE
        // =====================================================
        public DateTime RequestDate { get; set; }
            = DateTime.UtcNow;
    }
}