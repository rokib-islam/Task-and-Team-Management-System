using Task_and_Team_Management_System.DTOs;
using TaskStatus = Task_and_Team_Management_System.Enums.TaskStatus;

namespace Task_and_Team_Management_System.CQRS.Commands.Tasks
{
    public class UpdateTaskCommand : ICommand<TaskDto>
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public TaskStatus? Status { get; set; }
        public int? AssignedToId { get; set; }
        public int? TeamId { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
