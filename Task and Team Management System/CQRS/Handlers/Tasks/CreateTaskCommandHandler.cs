using MediatR;
using Microsoft.EntityFrameworkCore;
using Task_and_Team_Management_System.CQRS.Commands.Tasks;
using Task_and_Team_Management_System.CQRS.Messages;
using Task_and_Team_Management_System.Data;
using Task_and_Team_Management_System.DTOs;
using Task_and_Team_Management_System.Services;

namespace Task_and_Team_Management_System.CQRS.Handlers.Tasks
{
    public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, TaskDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileLoggerService _logger;
        private readonly ICurrentUserService _currentUserService;
        private readonly IRabbitMQService _rabbitMQService;

        public CreateTaskCommandHandler(
            ApplicationDbContext context, 
            IFileLoggerService logger,
            ICurrentUserService currentUserService,
            IRabbitMQService rabbitMQService)
        {
            _context = context;
            _logger = logger;
            _currentUserService = currentUserService;
            _rabbitMQService = rabbitMQService;
        }

        public async Task<TaskDto> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = _currentUserService.GetUserId();
            if (!currentUserId.HasValue)
            {
                throw new UnauthorizedAccessException("User not authenticated");
            }

            await _logger.LogInformationAsync($"Creating new task: {request.Title}");

            var task = new Models.Task
            {
                Title = request.Title,
                Description = request.Description,
                Status = request.Status,
                AssignedToId = request.AssignedToId,
                CreatedById = currentUserId.Value,
                TeamId = request.TeamId,
                DueDate = request.DueDate,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync(cancellationToken);

            // Load related data for response
            await _context.Entry(task)
                .Reference(t => t.CreatedBy)
                .LoadAsync(cancellationToken);

            if (task.AssignedToId.HasValue)
            {
                await _context.Entry(task)
                    .Reference(t => t.AssignedTo)
                    .LoadAsync(cancellationToken);
            }

            if (task.TeamId.HasValue)
            {
                await _context.Entry(task)
                    .Reference(t => t.Team)
                    .LoadAsync(cancellationToken);
            }

            await _logger.LogInformationAsync($"Task created successfully with ID: {task.Id}");

            // Publish RabbitMQ message
            try
            {
                var taskCreatedMessage = new TaskCreatedMessage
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
                    CreatedAt = task.CreatedAt,
                    DueDate = task.DueDate
                };

                _rabbitMQService.PublishTaskCreated(taskCreatedMessage);
                await _logger.LogInformationAsync($"Task created message published to RabbitMQ for task ID: {task.Id}");
            }
            catch (Exception ex)
            {
                await _logger.LogErrorAsync($"Failed to publish task created message to RabbitMQ: {ex.Message}");
                // Don't throw here - we don't want to fail the task creation if messaging fails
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
