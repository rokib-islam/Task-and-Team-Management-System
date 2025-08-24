using MediatR;
using Microsoft.EntityFrameworkCore;
using Task_and_Team_Management_System.CQRS.Commands.Teams;
using Task_and_Team_Management_System.Data;
using Task_and_Team_Management_System.Services;

namespace Task_and_Team_Management_System.CQRS.Handlers.Teams
{
    public class DeleteTeamCommandHandler : IRequestHandler<DeleteTeamCommand, bool>
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileLoggerService _logger;

        public DeleteTeamCommandHandler(ApplicationDbContext context, IFileLoggerService logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteTeamCommand request, CancellationToken cancellationToken)
        {
            await _logger.LogInformationAsync($"Deleting team with ID: {request.Id}");

            var team = await _context.Teams
                .Include(t => t.TeamMembers)
                .Include(t => t.Tasks)
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (team == null)
            {
                await _logger.LogWarningAsync($"Team with ID {request.Id} not found");
                return false;
            }

            // Remove team memberships
            _context.TeamMembers.RemoveRange(team.TeamMembers);

            // Set team tasks to null
            foreach (var task in team.Tasks)
            {
                task.TeamId = null;
            }

            _context.Teams.Remove(team);
            await _context.SaveChangesAsync(cancellationToken);

            await _logger.LogInformationAsync($"Team {request.Id} deleted successfully");

            return true;
        }
    }
}
