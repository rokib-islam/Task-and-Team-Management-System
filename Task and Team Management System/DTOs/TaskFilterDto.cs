using TaskStatus = Task_and_Team_Management_System.Enums.TaskStatus;

namespace Task_and_Team_Management_System.DTOs
{
    public class TaskFilterDto : PaginationRequest
    {
        public TaskStatus? Status { get; set; }
        public int? AssignedToId { get; set; }
        public int? TeamId { get; set; }
        public DateTime? DueDateFrom { get; set; }
        public DateTime? DueDateTo { get; set; }
        public string? SearchTerm { get; set; }
    }
}
