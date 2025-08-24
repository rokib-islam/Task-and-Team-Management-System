using Task_and_Team_Management_System.Enums;

namespace Task_and_Team_Management_System.DTOs
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public DateTime Expires { get; set; }
    }
}
