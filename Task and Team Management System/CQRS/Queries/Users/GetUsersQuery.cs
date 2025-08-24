using Task_and_Team_Management_System.DTOs;

namespace Task_and_Team_Management_System.CQRS.Queries.Users
{
    public class GetUsersQuery : PaginationRequest, IQuery<PaginatedResponse<UserDto>>
    {
    }
}
