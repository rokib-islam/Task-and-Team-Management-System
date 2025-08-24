using FluentValidation;
using TaskStatus = Task_and_Team_Management_System.Enums.TaskStatus;

namespace Task_and_Team_Management_System.Validators
{
    public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
    {
        public CreateTaskRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Task title is required")
                .MinimumLength(3).WithMessage("Task title must be at least 3 characters long")
                .MaximumLength(200).WithMessage("Task title cannot exceed 200 characters");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Task description is required")
                .MinimumLength(10).WithMessage("Task description must be at least 10 characters long")
                .MaximumLength(1000).WithMessage("Task description cannot exceed 1000 characters");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Invalid task status")
                .NotEqual(TaskStatus.Done).WithMessage("New tasks cannot be marked as completed");

            RuleFor(x => x.AssignedToId)
                .GreaterThan(0).When(x => x.AssignedToId.HasValue)
                .WithMessage("Assigned user ID must be greater than 0 when provided");

            RuleFor(x => x.TeamId)
                .GreaterThan(0).When(x => x.TeamId.HasValue)
                .WithMessage("Team ID must be greater than 0 when provided");

            RuleFor(x => x.DueDate)
                .GreaterThan(DateTime.UtcNow).When(x => x.DueDate.HasValue)
                .WithMessage("Due date must be in the future");
        }
    }

    public class CreateTaskRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TaskStatus Status { get; set; }
        public int? AssignedToId { get; set; }
        public int? TeamId { get; set; }
        public DateTime? DueDate { get; set; }
    }

    public class UpdateTaskRequestValidator : AbstractValidator<UpdateTaskRequest>
    {
        public UpdateTaskRequestValidator()
        {
            RuleFor(x => x.Title)
                .MinimumLength(3).When(x => !string.IsNullOrEmpty(x.Title))
                .WithMessage("Task title must be at least 3 characters long")
                .MaximumLength(200).When(x => !string.IsNullOrEmpty(x.Title))
                .WithMessage("Task title cannot exceed 200 characters");

            RuleFor(x => x.Description)
                .MinimumLength(10).When(x => !string.IsNullOrEmpty(x.Description))
                .WithMessage("Task description must be at least 10 characters long")
                .MaximumLength(1000).When(x => !string.IsNullOrEmpty(x.Description))
                .WithMessage("Task description cannot exceed 1000 characters");

            RuleFor(x => x.Status)
                .IsInEnum().When(x => x.Status.HasValue)
                .WithMessage("Invalid task status");

            RuleFor(x => x.AssignedToId)
                .GreaterThan(0).When(x => x.AssignedToId.HasValue)
                .WithMessage("Assigned user ID must be greater than 0 when provided");

            RuleFor(x => x.TeamId)
                .GreaterThan(0).When(x => x.TeamId.HasValue)
                .WithMessage("Team ID must be greater than 0 when provided");

            RuleFor(x => x.DueDate)
                .GreaterThan(DateTime.UtcNow).When(x => x.DueDate.HasValue)
                .WithMessage("Due date must be in the future");
        }
    }

    public class UpdateTaskRequest
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public TaskStatus? Status { get; set; }
        public int? AssignedToId { get; set; }
        public int? TeamId { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
