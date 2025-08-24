using Task_and_Team_Management_System.DTOs;

namespace Task_and_Team_Management_System.CQRS.Commands.Teams
{
    public class UpdateTeamCommand : ICommand<TeamDto>
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public List<int>? MemberIds { get; set; }
    }
}
