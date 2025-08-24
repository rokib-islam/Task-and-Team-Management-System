using Task_and_Team_Management_System.Enums;

namespace Task_and_Team_Management_System.Services
{
    public interface ICurrentUserService
    {
        int? GetUserId();
        string? GetUserEmail();
        UserRole? GetUserRole();
        string? GetUserName();
        bool IsAuthenticated();
        bool IsInRole(UserRole role);
        bool IsInAnyRole(params UserRole[] roles);
    }
}
