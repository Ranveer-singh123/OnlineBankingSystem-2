using System.ComponentModel.DataAnnotations;

namespace OnlineBankingSystem.Models
{
    public class ChequeBookRequest
    {
        // ============================================
        // REQUEST ID
        // ============================================
        [Key]
        public int Id { get; set; }


        // ============================================
        // BANK ACCOUNT RELATIONSHIP
        // ============================================
        public int BankAccountId { get; set; }

        public BankAccount? BankAccount { get; set; }


        // ============================================
        // NUMBER OF CHEQUE LEAVES
        // ============================================
        [Range(10, 100)]
        public int NumberOfLeaves { get; set; }


        // ============================================
        // REQUEST STATUS
        // Pending / Approved / Rejected
        // ============================================
        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Pending";


        // ============================================
        // REQUEST DATE
        // ============================================
        public DateTime RequestDate { get; set; }
            = DateTime.UtcNow;
    }
}