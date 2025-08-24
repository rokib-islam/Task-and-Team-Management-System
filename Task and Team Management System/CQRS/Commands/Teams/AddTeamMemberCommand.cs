using MediatR;
using Task_and_Team_Management_System.DTOs;

namespace Task_and_Team_Management_System.CQRS.Commands.Teams
{
    public class AddTeamMemberCommand : IRequest<TeamMemberDto>
    {
        public int TeamId { get; set; }
        public int UserId { get; set; }
    }
}
