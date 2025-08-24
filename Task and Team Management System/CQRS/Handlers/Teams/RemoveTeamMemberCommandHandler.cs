using MediatR;
using Microsoft.EntityFrameworkCore;
using Task_and_Team_Management_System.CQRS.Commands.Teams;
using Task_and_Team_Management_System.Data;
using Task_and_Team_Management_System.Services;

namespace Task_and_Team_Management_System.CQRS.Handlers.Teams
{
    public class RemoveTeamMemberCommandHandler : IRequestHandler<RemoveTeamMemberCommand, bool>
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileLoggerService _logger;

        public RemoveTeamMemberCommandHandler(ApplicationDbContext context, IFileLoggerService logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<bool> Handle(RemoveTeamMemberCommand request, CancellationToken cancellationToken)
        {
            await _logger.LogInformationAsync($"Removing user {request.UserId} from team {request.TeamId}");

            var teamMember = await _context.TeamMembers
                .FirstOrDefaultAsync(tm => tm.TeamId == request.TeamId && tm.UserId == request.UserId, cancellationToken);

            if (teamMember == null)
            {
                await _logger.LogWarningAsync($"User {request.UserId} is not a member of team {request.TeamId}");
                throw new KeyNotFoundException("User is not a member of this team");
            }

            _context.TeamMembers.Remove(teamMember);
            await _context.SaveChangesAsync(cancellationToken);

            await _logger.LogInformationAsync($"User {request.UserId} successfully removed from team {request.TeamId}");

            return true;
        }
    }
}
