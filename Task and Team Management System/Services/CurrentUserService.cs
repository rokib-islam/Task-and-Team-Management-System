using System.Security.Claims;
using Task_and_Team_Management_System.Enums;

namespace Task_and_Team_Management_System.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int? GetUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("UserId")?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : null;
        }

        public string? GetUserEmail()
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Email)?.Value;
        }

        public UserRole? GetUserRole()
        {
            var roleClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("UserRole")?.Value;
            return Enum.TryParse<UserRole>(roleClaim, out var role) ? role : null;
        }

        public string? GetUserName()
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value;
        }

        public bool IsAuthenticated()
        {
            return _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
        }

        public bool IsInRole(UserRole role)
        {
            var userRole = GetUserRole();
            return userRole == role;
        }

        public bool IsInAnyRole(params UserRole[] roles)
        {
            var userRole = GetUserRole();
            return userRole.HasValue && roles.Contains(userRole.Value);
        }
    }
}
