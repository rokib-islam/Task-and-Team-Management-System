using Task_and_Team_Management_System.DTOs;
using Task_and_Team_Management_System.Models;

namespace Task_and_Team_Management_System.Services
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
        string GenerateJwtToken(User user);
        Task<User?> GetUserByEmailAsync(string email);
        bool VerifyPassword(string password, string storedPassword);
    }
}
