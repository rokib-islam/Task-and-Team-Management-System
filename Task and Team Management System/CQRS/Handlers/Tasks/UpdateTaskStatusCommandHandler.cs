using MediatR;
using Microsoft.EntityFrameworkCore;
using Task_and_Team_Management_System.CQRS.Commands.Tasks;
using Task_and_Team_Management_System.Data;
using Task_and_Team_Management_System.DTOs;
using Task_and_Team_Management_System.Enums;
using TaskStatus = Task_and_Team_Management_System.Enums.TaskStatus;
using Task_and_Team_Management_System.Services;

namespace Task_and_Team_Management_System.CQRS.Handlers.Tasks
{
    public class UpdateTaskStatusCommandHandler : IRequestHandler<UpdateTaskStatusCommand, TaskDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileLoggerService _logger;
        private readonly ICurrentUserService _currentUserService;

        public UpdateTaskStatusCommandHandler(
            ApplicationDbContext context,
            IFileLoggerService logger,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _logger = logger;
            _currentUserService = currentUserService;
        }

        public async Task<TaskDto> Handle(UpdateTaskStatusCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = _currentUserService.GetUserId();
            var currentUserRole = _currentUserService.GetUserRole();

            if (!currentUserId.HasValue)
            {
                throw new UnauthorizedAccessException("User not authenticated");
            }

            await _logger.LogInformationAsync($"Updating task {request.Id} status to {request.Status}");

            var task = await _context.Tasks
                .Include(t => t.CreatedBy)
                .Include(t => t.AssignedTo)
                .Include(t => t.Team)
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (task == null)
            {
                await _logger.LogWarningAsync($"Task with ID {request.Id} not found");
                throw new KeyNotFoundException($"Task with ID {request.Id} not found");
            }

            // Check permissions
            // Employees can only update status of tasks assigned to them
            if (currentUserRole == UserRole.Employee && task.AssignedToId != currentUserId.Value)
            {
                await _logger.LogWarningAsync($"User {currentUserId} attempted to update unassigned task {request.Id}");
                throw new UnauthorizedAccessException("You can only update tasks assigned to you");
            }

            task.Status = request.Status;
            task.UpdatedAt = DateTime.UtcNow;

            // Set CompletedAt if status is Done
            if (request.Status == TaskStatus.Done && !task.CompletedAt.HasValue)
            {
                task.CompletedAt = DateTime.UtcNow;
            }
            else if (request.Status != TaskStatus.Done)
            {
                task.CompletedAt = null;
            }

            await _context.SaveChangesAsync(cancellationToken);

            await _logger.LogInformationAsync($"Task {task.Id} status updated successfully");

            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                AssignedToId = task.AssignedToId,
                AssignedToName = task.AssignedTo?.FullName,
                CreatedById = task.CreatedById,
                CreatedByName = task.CreatedBy.FullName,
                TeamId = task.TeamId,
                TeamName = task.Team?.Name,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt,
                DueDate = task.DueDate,
                CompletedAt = task.CompletedAt
            };
        }
    }
}
