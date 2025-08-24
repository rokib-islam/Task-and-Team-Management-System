using System.Text.Json.Serialization;
using Task_and_Team_Management_System.Enums;
using TaskStatus = Task_and_Team_Management_System.Enums.TaskStatus;

namespace Task_and_Team_Management_System.CQRS.Messages
{
    public class TaskCreatedMessage
    {
        public int TaskId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TaskStatus Status { get; set; }
        public int? AssignedToId { get; set; }
        public string? AssignedToName { get; set; }
        public int CreatedById { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public int? TeamId { get; set; }
        public string? TeamName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        public string Action { get; set; } = "TaskCreated";
        public DateTime MessageTimestamp { get; set; } = DateTime.UtcNow;
    }

    public class TaskUpdatedMessage
    {
        public int TaskId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TaskStatus Status { get; set; }
        public int? AssignedToId { get; set; }
        public string? AssignedToName { get; set; }
        public int CreatedById { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public int? TeamId { get; set; }
        public string? TeamName { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string Action { get; set; } = "TaskUpdated";
        public DateTime MessageTimestamp { get; set; } = DateTime.UtcNow;
        public string UpdatedBy { get; set; } = string.Empty;
    }

    public class TaskStatusChangedMessage
    {
        public int TaskId { get; set; }
        public string Title { get; set; } = string.Empty;
        public TaskStatus OldStatus { get; set; }
        public TaskStatus NewStatus { get; set; }
        public int? AssignedToId { get; set; }
        public string? AssignedToName { get; set; }
        public int CreatedById { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public int? TeamId { get; set; }
        public string? TeamName { get; set; }
        public DateTime StatusChangedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string Action { get; set; } = "TaskStatusChanged";
        public DateTime MessageTimestamp { get; set; } = DateTime.UtcNow;
        public string ChangedBy { get; set; } = string.Empty;
    }
}
