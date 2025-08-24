using Task_and_Team_Management_System.DTOs;
using TaskStatus = Task_and_Team_Management_System.Enums.TaskStatus;

namespace Task_and_Team_Management_System.CQRS.Commands.Tasks
{
    public class UpdateTaskStatusCommand : ICommand<TaskDto>
    {
        public int Id { get; set; }
        public TaskStatus Status { get; set; }
    }
}
