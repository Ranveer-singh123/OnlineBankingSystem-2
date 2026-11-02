using System.ComponentModel.DataAnnotations;

namespace OnlineBankingSystem.DTOs.AddressChangeRequest
{
    public class CreateAddressChangeRequestDto
    {
        // ============================================
        // NEW ADDRESS
        // ============================================
        [Required]
        [MaxLength(500)]
        public string NewAddress { get; set; } = string.Empty;
    }
}