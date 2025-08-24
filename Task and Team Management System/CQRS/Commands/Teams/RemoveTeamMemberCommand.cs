using MediatR;

namespace Task_and_Team_Management_System.CQRS.Commands.Teams
{
    public class RemoveTeamMemberCommand : IRequest<bool>
    {
        public int TeamId { get; set; }
        public int UserId { get; set; }
    }
}
