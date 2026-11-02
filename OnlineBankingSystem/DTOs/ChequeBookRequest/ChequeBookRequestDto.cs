namespace OnlineBankingSystem.DTOs.ChequeBookRequest
{
    public class ChequeBookRequestDto
    {
        // ============================================
        // REQUEST ID
        // ============================================
        public int Id { get; set; }

        // ============================================
        // BANK ACCOUNT NUMBER
        // ============================================
        public string AccountNumber { get; set; } = string.Empty;

        // ============================================
        // NUMBER OF CHEQUE LEAVES
        // ============================================
        public int NumberOfLeaves { get; set; }

        // ============================================
        // REQUEST STATUS
        // Pending / Approved / Rejected
        // ============================================
        public string Status { get; set; } = string.Empty;

        // ============================================
        // REQUEST DATE
        // ============================================
        public DateTime RequestDate { get; set; }
    }
}