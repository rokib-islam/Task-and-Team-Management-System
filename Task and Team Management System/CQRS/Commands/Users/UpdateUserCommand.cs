using Task_and_Team_Management_System.DTOs;
using Task_and_Team_Management_System.Enums;

namespace Task_and_Team_Management_System.CQRS.Commands.Users
{
    public class UpdateUserCommand : ICommand<UserDto>
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public UserRole? Role { get; set; }
        public string? Password { get; set; }
    }
}
