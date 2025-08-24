using Task_and_Team_Management_System.DTOs;
using TaskStatus = Task_and_Team_Management_System.Enums.TaskStatus;

namespace Task_and_Team_Management_System.CQRS.Commands.Tasks
{
    public class CreateTaskCommand : ICommand<TaskDto>
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int? AssignedToId { get; set; }
        public int? TeamId { get; set; }
        public DateTime? DueDate { get; set; }
        public TaskStatus Status { get; set; } = TaskStatus.Todo;
    }
}
