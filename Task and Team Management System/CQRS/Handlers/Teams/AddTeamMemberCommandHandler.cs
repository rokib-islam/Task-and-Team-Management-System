using MediatR;
using Microsoft.EntityFrameworkCore;
using Task_and_Team_Management_System.CQRS.Commands.Teams;
using Task_and_Team_Management_System.Data;
using Task_and_Team_Management_System.DTOs;
using Task_and_Team_Management_System.Models;
using Task_and_Team_Management_System.Services;

namespace Task_and_Team_Management_System.CQRS.Handlers.Teams
{
    public class AddTeamMemberCommandHandler : IRequestHandler<AddTeamMemberCommand, TeamMemberDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileLoggerService _logger;

        public AddTeamMemberCommandHandler(ApplicationDbContext context, IFileLoggerService logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<TeamMemberDto> Handle(AddTeamMemberCommand request, CancellationToken cancellationToken)
        {
            await _logger.LogInformationAsync($"Adding user {request.UserId} to team {request.TeamId}");

            var team = await _context.Teams
                .FirstOrDefaultAsync(t => t.Id == request.TeamId, cancellationToken);

            if (team == null)
            {
                await _logger.LogWarningAsync($"Team with ID {request.TeamId} not found");
                throw new KeyNotFoundException($"Team with ID {request.TeamId} not found");
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

            if (user == null)
            {
                await _logger.LogWarningAsync($"User with ID {request.UserId} not found");
                throw new KeyNotFoundException($"User with ID {request.UserId} not found");
            }

            var existingMember = await _context.TeamMembers
                .FirstOrDefaultAsync(tm => tm.TeamId == request.TeamId && tm.UserId == request.UserId, cancellationToken);

            if (existingMember != null)
            {
                await _logger.LogWarningAsync($"User {request.UserId} is already a member of team {request.TeamId}");
                throw new InvalidOperationException("User is already a member of this team");
            }

            var teamMember = new TeamMember
            {
                TeamId = request.TeamId,
                UserId = request.UserId,
                JoinedAt = DateTime.UtcNow
            };

            _context.TeamMembers.Add(teamMember);
            await _context.SaveChangesAsync(cancellationToken);

            await _logger.LogInformationAsync($"User {request.UserId} successfully added to team {request.TeamId}");

            return new TeamMemberDto
            {
                Id = teamMember.Id,
                TeamId = teamMember.TeamId,
                TeamName = team.Name,
                UserId = teamMember.UserId,
                UserName = user.FullName,
                JoinedAt = teamMember.JoinedAt
            };
        }
    }
}
