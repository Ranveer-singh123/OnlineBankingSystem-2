namespace OnlineBankingSystem.DTOs.AddressChangeRequest
{
    public class AddressChangeRequestDto
    {
        // ============================================
        // REQUEST ID
        // ============================================
        public int Id { get; set; }

        // ============================================
        // ACCOUNT NUMBER
        // ============================================
        public string AccountNumber { get; set; } = string.Empty;

        // ============================================
        // CURRENT ADDRESS
        // ============================================
        public string CurrentAddress { get; set; } = string.Empty;

        // ============================================
        // NEW ADDRESS
        // ============================================
        public string NewAddress { get; set; } = string.Empty;

        // ============================================
        // REQUEST STATUS
        // ============================================
        public string Status { get; set; } = string.Empty;

        // ============================================
        // REQUEST DATE
        // ============================================
        public DateTime RequestDate { get; set; }
    }
}