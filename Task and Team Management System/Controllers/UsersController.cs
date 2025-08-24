using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task_and_Team_Management_System.Attributes;
using Task_and_Team_Management_System.Data;
using Task_and_Team_Management_System.Enums;
using Task_and_Team_Management_System.Services;
using Task_and_Team_Management_System.CQRS.Commands.Users;
using Task_and_Team_Management_System.Validators;
using MediatR;
using FluentValidation;

namespace Task_and_Team_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMediator _mediator;

        public UsersController(ApplicationDbContext context, ICurrentUserService currentUserService, IMediator mediator)
        {
            _context = context;
            _currentUserService = currentUserService;
            _mediator = mediator;
        }

        [HttpPost]
        [AuthorizeRole(UserRole.Admin)]
        public async Task<ActionResult> CreateUser([FromBody] CreateUserRequest request)
        {
            try
            {
                // Validate the request using FluentValidation
                var validator = new CreateUserRequestValidator();
                var validationResult = await validator.ValidateAsync(request);
                
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return BadRequest(new { message = "Validation failed", errors });
                }

                // Convert to command
                var command = new CreateUserCommand
                {
                    FullName = request.FullName,
                    Email = request.Email,
                    Password = request.Password,
                    Role = request.Role
                };

                var result = await _mediator.Send(command);
                return CreatedAtAction(nameof(GetUsers), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating user", error = ex.Message });
            }
        }

        [HttpGet]
        [AuthorizeRole(UserRole.Admin, UserRole.Manager)]
        public async Task<ActionResult> GetUsers()
        {
            try
            {
                var users = await _context.Users
                    .Select(u => new
                    {
                        u.Id,
                        u.FullName,
                        u.Email,
                        u.Role,
                        u.CreatedAt
                    })
                    .ToListAsync();

                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching users", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [AuthorizeRole(UserRole.Admin)]
        public async Task<ActionResult> UpdateUser(int id, [FromBody] UpdateUserRequest request)
        {
            try
            {
                // Validate the request using FluentValidation
                var validator = new UpdateUserRequestValidator();
                var validationResult = await validator.ValidateAsync(request);
                
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return BadRequest(new { message = "Validation failed", errors });
                }

                // Convert to command
                var command = new UpdateUserCommand
                {
                    Id = id,
                    FullName = request.FullName,
                    Email = request.Email,
                    Role = request.Role
                };

                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "User not found" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating user", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [AuthorizeRole(UserRole.Admin)]
        public async Task<ActionResult> DeleteUser(int id)
        {
            try
            {
                var command = new DeleteUserCommand(id);
                await _mediator.Send(command);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "User not found" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting user", error = ex.Message });
            }
        }
    }
}
