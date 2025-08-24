using MediatR;
using Microsoft.EntityFrameworkCore;
using Task_and_Team_Management_System.CQRS.Commands.Users;
using Task_and_Team_Management_System.Data;
using Task_and_Team_Management_System.DTOs;
using Task_and_Team_Management_System.Models;
using Task_and_Team_Management_System.Services;

namespace Task_and_Team_Management_System.CQRS.Handlers.Users
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileLoggerService _logger;

        public CreateUserCommandHandler(ApplicationDbContext context, IFileLoggerService logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            await _logger.LogInformationAsync($"Creating new user with email: {request.Email}");

            // Check if user already exists
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

            if (existingUser != null)
            {
                await _logger.LogWarningAsync($"User with email {request.Email} already exists");
                throw new InvalidOperationException($"User with email {request.Email} already exists");
            }

            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                Password = request.Password,
                Role = request.Role,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);

            await _logger.LogInformationAsync($"User created successfully with ID: {user.Id}");

            return new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }
    }
}
