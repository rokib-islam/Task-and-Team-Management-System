using MediatR;
using Microsoft.EntityFrameworkCore;
using Task_and_Team_Management_System.CQRS.Commands.Teams;
using Task_and_Team_Management_System.Data;
using Task_and_Team_Management_System.DTOs;
using Task_and_Team_Management_System.Models;
using Task_and_Team_Management_System.Services;

namespace Task_and_Team_Management_System.CQRS.Handlers.Teams
{
    public class CreateTeamCommandHandler : IRequestHandler<CreateTeamCommand, TeamDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileLoggerService _logger;

        public CreateTeamCommandHandler(ApplicationDbContext context, IFileLoggerService logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<TeamDto> Handle(CreateTeamCommand request, CancellationToken cancellationToken)
        {
            await _logger.LogInformationAsync($"Creating new team: {request.Name}");

            var team = new Team
            {
                Name = request.Name,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Teams.Add(team);
            await _context.SaveChangesAsync(cancellationToken);

            // Add team members if provided
            if (request.MemberIds.Any())
            {
                var validUserIds = await _context.Users
                    .Where(u => request.MemberIds.Contains(u.Id))
                    .Select(u => u.Id)
                    .ToListAsync(cancellationToken);

                foreach (var userId in validUserIds)
                {
                    _context.TeamMembers.Add(new TeamMember
                    {
                        TeamId = team.Id,
                        UserId = userId,
                        JoinedAt = DateTime.UtcNow
                    });
                }

                await _context.SaveChangesAsync(cancellationToken);
            }

            await _logger.LogInformationAsync($"Team created successfully with ID: {team.Id}");

            return new TeamDto
            {
                Id = team.Id,
                Name = team.Name,
                Description = team.Description,
                CreatedAt = team.CreatedAt,
                UpdatedAt = team.UpdatedAt
            };
        }
    }
}
