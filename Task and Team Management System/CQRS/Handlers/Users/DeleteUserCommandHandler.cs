using MediatR;
using Microsoft.EntityFrameworkCore;
using Task_and_Team_Management_System.CQRS.Commands.Users;
using Task_and_Team_Management_System.Data;
using Task_and_Team_Management_System.Services;

namespace Task_and_Team_Management_System.CQRS.Handlers.Users
{
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileLoggerService _logger;

        public DeleteUserCommandHandler(ApplicationDbContext context, IFileLoggerService logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            await _logger.LogInformationAsync($"Deleting user with ID: {request.Id}");

            var user = await _context.Users
                .Include(u => u.AssignedTasks)
                .Include(u => u.CreatedTasks)
                .Include(u => u.TeamMemberships)
                .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

            if (user == null)
            {
                await _logger.LogWarningAsync($"User with ID {request.Id} not found");
                return false;
            }

            // Check if user has created tasks
            if (user.CreatedTasks.Any())
            {
                await _logger.LogWarningAsync($"Cannot delete user {request.Id} with created tasks");
                throw new InvalidOperationException("Cannot delete user with created tasks. Please reassign or delete the tasks first.");
            }

            // Set assigned tasks to null
            foreach (var task in user.AssignedTasks)
            {
                task.AssignedToId = null;
            }

            // Remove team memberships
            _context.TeamMembers.RemoveRange(user.TeamMemberships);

            _context.Users.Remove(user);
            await _context.SaveChangesAsync(cancellationToken);

            await _logger.LogInformationAsync($"User {request.Id} deleted successfully");

            return true;
        }
    }
}
