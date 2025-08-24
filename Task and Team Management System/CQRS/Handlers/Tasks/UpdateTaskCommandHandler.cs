using MediatR;
using Microsoft.EntityFrameworkCore;
using Task_and_Team_Management_System.CQRS.Commands.Tasks;
using Task_and_Team_Management_System.CQRS.Messages;
using Task_and_Team_Management_System.Data;
using Task_and_Team_Management_System.DTOs;
using Task_and_Team_Management_System.Enums;
using TaskStatus = Task_and_Team_Management_System.Enums.TaskStatus;
using Task_and_Team_Management_System.Services;

namespace Task_and_Team_Management_System.CQRS.Handlers.Tasks
{
    public class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, TaskDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileLoggerService _logger;
        private readonly IRabbitMQService _rabbitMQService;
        private readonly ICurrentUserService _currentUserService;

        public UpdateTaskCommandHandler(
            ApplicationDbContext context, 
            IFileLoggerService logger,
            IRabbitMQService rabbitMQService,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _logger = logger;
            _rabbitMQService = rabbitMQService;
            _currentUserService = currentUserService;
        }

        public async Task<TaskDto> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
        {
            await _logger.LogInformationAsync($"Updating task with ID: {request.Id}");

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

            var oldStatus = task.Status;
            var currentUserId = _currentUserService.GetUserId();
            var updatedBy = currentUserId.HasValue ? 
                await _context.Users.Where(u => u.Id == currentUserId.Value).Select(u => u.FullName).FirstOrDefaultAsync(cancellationToken) ?? "Unknown" : 
                "Unknown";

            // Update only provided fields
            if (!string.IsNullOrEmpty(request.Title))
                task.Title = request.Title;

            if (request.Description != null)
                task.Description = request.Description;

            if (request.Status.HasValue)
            {
                task.Status = request.Status.Value;
                
                // Set CompletedAt if status is Done
                if (request.Status.Value == TaskStatus.Done && !task.CompletedAt.HasValue)
                {
                    task.CompletedAt = DateTime.UtcNow;
                }
                else if (request.Status.Value != TaskStatus.Done)
                {
                    task.CompletedAt = null;
                }
            }

            if (request.AssignedToId.HasValue || request.AssignedToId == null)
            {
                task.AssignedToId = request.AssignedToId;
                if (request.AssignedToId.HasValue)
                {
                    await _context.Entry(task)
                        .Reference(t => t.AssignedTo)
                        .LoadAsync(cancellationToken);
                }
            }

            if (request.TeamId.HasValue || request.TeamId == null)
            {
                task.TeamId = request.TeamId;
                if (request.TeamId.HasValue)
                {
                    await _context.Entry(task)
                        .Reference(t => t.Team)
                        .LoadAsync(cancellationToken);
                }
            }

            if (request.DueDate.HasValue || request.DueDate == null)
                task.DueDate = request.DueDate;

            task.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            await _logger.LogInformationAsync($"Task {task.Id} updated successfully");

            // Publish RabbitMQ messages
            try
            {
                // Publish task updated message
                var taskUpdatedMessage = new TaskUpdatedMessage
                {
                    TaskId = task.Id,
                    Title = task.Title,
                    Description = task.Description,
                    Status = task.Status,
                    AssignedToId = task.AssignedToId,
                    AssignedToName = task.AssignedTo?.FullName,
                    CreatedById = task.CreatedById,
                    CreatedByName = task.CreatedBy.FullName,
                    TeamId = task.TeamId,
                    TeamName = task.Team?.Name,
                    UpdatedAt = task.UpdatedAt,
                    DueDate = task.DueDate,
                    CompletedAt = task.CompletedAt,
                    UpdatedBy = updatedBy
                };

                _rabbitMQService.PublishTaskUpdated(taskUpdatedMessage);

                // Publish status changed message if status was updated
                if (request.Status.HasValue && request.Status.Value != oldStatus)
                {
                    var taskStatusChangedMessage = new TaskStatusChangedMessage
                    {
                        TaskId = task.Id,
                        Title = task.Title,
                        OldStatus = oldStatus,
                        NewStatus = request.Status.Value,
                        AssignedToId = task.AssignedToId,
                        AssignedToName = task.AssignedTo?.FullName,
                        CreatedById = task.CreatedById,
                        CreatedByName = task.CreatedBy.FullName,
                        TeamId = task.TeamId,
                        TeamName = task.Team?.Name,
                        StatusChangedAt = task.UpdatedAt,
                        CompletedAt = task.CompletedAt,
                        ChangedBy = updatedBy
                    };

                    _rabbitMQService.PublishTaskStatusChanged(taskStatusChangedMessage);
                    await _logger.LogInformationAsync($"Task status changed message published to RabbitMQ for task ID: {task.Id}");
                }

                await _logger.LogInformationAsync($"Task updated message published to RabbitMQ for task ID: {task.Id}");
            }
            catch (Exception ex)
            {
                await _logger.LogErrorAsync($"Failed to publish task messages to RabbitMQ: {ex.Message}");
                // Don't throw here - we don't want to fail the task update if messaging fails
            }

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
