using MediatR;
using Microsoft.EntityFrameworkCore;
using Task_and_Team_Management_System.CQRS.Commands.Users;
using Task_and_Team_Management_System.Data;
using Task_and_Team_Management_System.DTOs;
using Task_and_Team_Management_System.Services;

namespace Task_and_Team_Management_System.CQRS.Handlers.Users
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileLoggerService _logger;

        public UpdateUserCommandHandler(ApplicationDbContext context, IFileLoggerService logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            await _logger.LogInformationAsync($"Updating user with ID: {request.Id}");

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

            if (user == null)
            {
                await _logger.LogWarningAsync($"User with ID {request.Id} not found");
                throw new KeyNotFoundException($"User with ID {request.Id} not found");
            }

            // Update only provided fields
            if (!string.IsNullOrEmpty(request.FullName))
                user.FullName = request.FullName;

            if (!string.IsNullOrEmpty(request.Email))
            {
                // Check if new email is already taken
                var emailExists = await _context.Users
                    .AnyAsync(u => u.Email == request.Email && u.Id != request.Id, cancellationToken);

                if (emailExists)
                {
                    await _logger.LogWarningAsync($"Email {request.Email} is already taken");
                    throw new InvalidOperationException($"Email {request.Email} is already taken");
                }

                user.Email = request.Email;
            }

            if (request.Role.HasValue)
                user.Role = request.Role.Value;

            if (!string.IsNullOrEmpty(request.Password))
                user.Password = request.Password;

            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            await _logger.LogInformationAsync($"User {user.Id} updated successfully");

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
