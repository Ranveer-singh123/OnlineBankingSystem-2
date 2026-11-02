namespace OnlineBankingSystem.DTOs.Authentication
{
    public class CurrentUserDto
    {
        public int UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
    }
}