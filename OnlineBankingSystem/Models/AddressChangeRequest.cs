// =========================================================
// ADDRESS CHANGE REQUEST MODEL
// This model stores customer address change requests.
// =========================================================

using System.ComponentModel.DataAnnotations;

namespace OnlineBankingSystem.Models
{
    public class AddressChangeRequest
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
        // CURRENT ADDRESS
        // Address currently saved for the customer
        // =====================================================
        [Required]
        [MaxLength(500)]
        public string CurrentAddress { get; set; } = string.Empty;


        // =====================================================
        // NEW ADDRESS
        // Address customer wants to change to
        // =====================================================
        [Required]
        [MaxLength(500)]
        public string NewAddress { get; set; } = string.Empty;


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
