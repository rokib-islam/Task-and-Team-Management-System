using MediatR;
using Microsoft.EntityFrameworkCore;
using Task_and_Team_Management_System.CQRS.Queries.Users;
using Task_and_Team_Management_System.Data;
using Task_and_Team_Management_System.DTOs;
using Task_and_Team_Management_System.Services;

namespace Task_and_Team_Management_System.CQRS.Handlers.Users
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto?>
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileLoggerService _logger;

        public GetUserByIdQueryHandler(ApplicationDbContext context, IFileLoggerService logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            await _logger.LogInformationAsync($"Fetching user with ID: {request.Id}");

            var user = await _context.Users
                .Where(u => u.Id == request.Id)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    Role = u.Role,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (user == null)
            {
                await _logger.LogWarningAsync($"User with ID {request.Id} not found");
            }

            return user;
        }
    }
}
