using MediatR;
using Microsoft.EntityFrameworkCore;
using Task_and_Team_Management_System.CQRS.Queries.Users;
using Task_and_Team_Management_System.Data;
using Task_and_Team_Management_System.DTOs;
using Task_and_Team_Management_System.Services;
using System.Linq.Expressions;
using Task_and_Team_Management_System.Models;

namespace Task_and_Team_Management_System.CQRS.Handlers.Users
{
    public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, PaginatedResponse<UserDto>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileLoggerService _logger;

        public GetUsersQueryHandler(ApplicationDbContext context, IFileLoggerService logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<PaginatedResponse<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            await _logger.LogInformationAsync($"Fetching users - Page: {request.PageNumber}, Size: {request.PageSize}");

            var query = _context.Users.AsQueryable();

            // Apply sorting
            query = ApplySorting(query, request.SortBy, request.SortDescending);

            var totalCount = await query.CountAsync(cancellationToken);

            var users = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    Role = u.Role,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt
                })
                .ToListAsync(cancellationToken);

            await _logger.LogInformationAsync($"Retrieved {users.Count} users");

            return new PaginatedResponse<UserDto>(users, totalCount, request.PageNumber, request.PageSize);
        }

        private IQueryable<User> ApplySorting(IQueryable<User> query, string? sortBy, bool sortDescending)
        {
            Expression<Func<User, object>> keySelector = sortBy?.ToLower() switch
            {
                "fullname" => u => u.FullName,
                "email" => u => u.Email,
                "role" => u => u.Role,
                "createdat" => u => u.CreatedAt,
                _ => u => u.Id
            };

            return sortDescending
                ? query.OrderByDescending(keySelector)
                : query.OrderBy(keySelector);
        }
    }
}
