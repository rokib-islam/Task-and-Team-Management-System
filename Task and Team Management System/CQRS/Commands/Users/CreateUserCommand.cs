using MediatR;
using Task_and_Team_Management_System.DTOs;
using Task_and_Team_Management_System.Enums;

namespace Task_and_Team_Management_System.CQRS.Commands.Users
{
    public class CreateUserCommand : ICommand<UserDto>
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public UserRole Role { get; set; }
    }
}
