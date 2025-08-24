using Task_and_Team_Management_System.DTOs;

namespace Task_and_Team_Management_System.CQRS.Queries.Tasks
{
    public class GetTasksQuery : TaskFilterDto, IQuery<PaginatedResponse<TaskDto>>
    {
    }
}
