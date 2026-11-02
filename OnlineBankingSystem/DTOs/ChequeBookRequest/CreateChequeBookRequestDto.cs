using System.ComponentModel.DataAnnotations;

namespace OnlineBankingSystem.DTOs.ChequeBookRequest
{
    public class CreateChequeBookRequestDto
    {
        // ============================================
        // NUMBER OF CHEQUE LEAVES
        // ============================================
        [Range(
            10,
            100,
            ErrorMessage = "Number of cheque leaves must be between 10 and 100."
        )]
        public int NumberOfLeaves { get; set; }
    }
}