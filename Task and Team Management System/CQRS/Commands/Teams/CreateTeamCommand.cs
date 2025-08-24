using Task_and_Team_Management_System.DTOs;

namespace Task_and_Team_Management_System.CQRS.Commands.Teams
{
    public class CreateTeamCommand : ICommand<TeamDto>
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<int> MemberIds { get; set; } = new List<int>();
    }
}
