using MediatR;
using Microsoft.EntityFrameworkCore;
using Task_and_Team_Management_System.CQRS.Commands.Teams;
using Task_and_Team_Management_System.Data;
using Task_and_Team_Management_System.DTOs;
using Task_and_Team_Management_System.Models;
using Task_and_Team_Management_System.Services;

namespace Task_and_Team_Management_System.CQRS.Handlers.Teams
{
    public class UpdateTeamCommandHandler : IRequestHandler<UpdateTeamCommand, TeamDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileLoggerService _logger;

        public UpdateTeamCommandHandler(ApplicationDbContext context, IFileLoggerService logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<TeamDto> Handle(UpdateTeamCommand request, CancellationToken cancellationToken)
        {
            await _logger.LogInformationAsync($"Updating team with ID: {request.Id}");

            var team = await _context.Teams
                .Include(t => t.TeamMembers)
                .Include(t => t.Tasks)
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (team == null)
            {
                await _logger.LogWarningAsync($"Team with ID {request.Id} not found");
                throw new KeyNotFoundException($"Team with ID {request.Id} not found");
            }

            // Update team properties
            if (!string.IsNullOrEmpty(request.Name))
                team.Name = request.Name;

            if (request.Description != null)
                team.Description = request.Description;

            team.UpdatedAt = DateTime.UtcNow;

            // Update team members if provided
            if (request.MemberIds != null)
            {
                // Remove existing members
                _context.TeamMembers.RemoveRange(team.TeamMembers);

                // Add new members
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
            }

            await _context.SaveChangesAsync(cancellationToken);

            await _logger.LogInformationAsync($"Team {team.Id} updated successfully");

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
