using MediatR;
using Microsoft.EntityFrameworkCore;
using Task_and_Team_Management_System.CQRS.Queries.Tasks;
using Task_and_Team_Management_System.Data;
using Task_and_Team_Management_System.DTOs;
using Task_and_Team_Management_System.Enums;
using Task_and_Team_Management_System.Services;
using System.Linq.Expressions;

namespace Task_and_Team_Management_System.CQRS.Handlers.Tasks
{
    public class GetTasksQueryHandler : IRequestHandler<GetTasksQuery, PaginatedResponse<TaskDto>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileLoggerService _logger;
        private readonly ICurrentUserService _currentUserService;

        public GetTasksQueryHandler(
            ApplicationDbContext context,
            IFileLoggerService logger,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _logger = logger;
            _currentUserService = currentUserService;
        }

        public async Task<PaginatedResponse<TaskDto>> Handle(GetTasksQuery request, CancellationToken cancellationToken)
        {
            var currentUserId = _currentUserService.GetUserId();
            var currentUserRole = _currentUserService.GetUserRole();

            await _logger.LogInformationAsync($"Fetching tasks with filters - Page: {request.PageNumber}");

            var query = _context.Tasks
                .Include(t => t.CreatedBy)
                .Include(t => t.AssignedTo)
                .Include(t => t.Team)
                .AsQueryable();

            // Apply role-based filtering
            // Employees can only see tasks assigned to them or created by them
            if (currentUserRole == UserRole.Employee && currentUserId.HasValue)
            {
                query = query.Where(t => t.AssignedToId == currentUserId.Value || t.CreatedById == currentUserId.Value);
            }

            if (request.Status.HasValue)
            {
                query = query.Where(t => t.Status == request.Status.Value);
            }

            if (request.AssignedToId.HasValue)
            {
                query = query.Where(t => t.AssignedToId == request.AssignedToId.Value);
            }

            if (request.TeamId.HasValue)
            {
                query = query.Where(t => t.TeamId == request.TeamId.Value);
            }

            if (request.DueDateFrom.HasValue)
            {
                query = query.Where(t => t.DueDate >= request.DueDateFrom.Value);
            }

            if (request.DueDateTo.HasValue)
            {
                query = query.Where(t => t.DueDate <= request.DueDateTo.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var searchTerm = request.SearchTerm.ToLower();
                query = query.Where(t => 
                    t.Title.ToLower().Contains(searchTerm) || 
                    t.Description.ToLower().Contains(searchTerm));
            }

            query = ApplySorting(query, request.SortBy, request.SortDescending);

            var totalCount = await query.CountAsync(cancellationToken);

            var tasks = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(t => new TaskDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.Status,
                    AssignedToId = t.AssignedToId,
                    AssignedToName = t.AssignedTo != null ? t.AssignedTo.FullName : null,
                    CreatedById = t.CreatedById,
                    CreatedByName = t.CreatedBy.FullName,
                    TeamId = t.TeamId,
                    TeamName = t.Team != null ? t.Team.Name : null,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt,
                    DueDate = t.DueDate,
                    CompletedAt = t.CompletedAt
                })
                .ToListAsync(cancellationToken);

            await _logger.LogInformationAsync($"Retrieved {tasks.Count} tasks");

            return new PaginatedResponse<TaskDto>(tasks, totalCount, request.PageNumber, request.PageSize);
        }

        private IQueryable<Task_and_Team_Management_System.Models.Task> ApplySorting(IQueryable<Task_and_Team_Management_System.Models.Task> query, string? sortBy, bool sortDescending)
        {
            Expression<Func<Task_and_Team_Management_System.Models.Task, object>> keySelector = sortBy?.ToLower() switch
            {
                "title" => t => t.Title,
                "status" => t => t.Status,
                "duedate" => t => t.DueDate ?? DateTime.MaxValue,
                "createdat" => t => t.CreatedAt,
                "updatedat" => t => t.UpdatedAt,
                _ => t => t.Id
            };

            return sortDescending
                ? query.OrderByDescending(keySelector)
                : query.OrderBy(keySelector);
        }
    }
}
