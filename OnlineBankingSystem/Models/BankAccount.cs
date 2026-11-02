using System.ComponentModel.DataAnnotations;

namespace OnlineBankingSystem.Models
{
    public class BankAccount
    {
        // =========================================================
        // PRIMARY KEY
        // =========================================================

        [Key]
        public int Id { get; set; }


        // =========================================================
        // ACCOUNT NUMBER
        // =========================================================

        [Required]
        [MaxLength(20)]
        public string AccountNumber { get; set; } = string.Empty;


        // =========================================================
        // ACCOUNT TYPE
        // =========================================================

        [Required]
        [MaxLength(20)]
        public string AccountType { get; set; } = "Savings";


        // =========================================================
        // ACCOUNT BALANCE
        // =========================================================

        [Range(0, double.MaxValue)]
        public decimal Balance { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();


        // =========================================================
        // ACCOUNT STATUS
        // =========================================================

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Active";


        // =========================================================
        // CREATED DATE
        // =========================================================

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;


        // =========================================================
        // FOREIGN KEY
        // =========================================================

        public int ApplicationUserId { get; set; }


        // =========================================================
        // NAVIGATION PROPERTY
        // =========================================================

        public ApplicationUser? ApplicationUser { get; set; }

        // ============================================
        // TRANSACTION HISTORY
        // One Bank Account -> Many Transactions
        // ============================================
        public ICollection<BankTransaction> Transactions { get; set; }
            = new List<BankTransaction>();

        // ============================================
        // CHEQUE BOOK REQUESTS
        // ============================================
        public ICollection<ChequeBookRequest> ChequeBookRequests { get; set; }
            = new List<ChequeBookRequest>();

        // ============================================
        // ADDRESS CHANGE REQUESTS
        // ============================================
        public ICollection<AddressChangeRequest> AddressChangeRequests { get; set; }
            = new List<AddressChangeRequest>();

        // ============================================
        // STOP PAYMENT REQUESTS
        // ============================================
        public ICollection<StopPaymentRequest> StopPaymentRequests { get; set; }
            = new List<StopPaymentRequest>();

    }
}
