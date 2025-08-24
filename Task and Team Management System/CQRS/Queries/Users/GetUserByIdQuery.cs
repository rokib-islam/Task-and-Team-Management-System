using Task_and_Team_Management_System.DTOs;

namespace Task_and_Team_Management_System.CQRS.Queries.Users
{
    public class GetUserByIdQuery : IQuery<UserDto?>
    {
        public int Id { get; set; }

        public GetUserByIdQuery(int id)
        {
            Id = id;
        }
    }
}
