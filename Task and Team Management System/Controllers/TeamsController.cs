using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Task_and_Team_Management_System.Attributes;
using Task_and_Team_Management_System.CQRS.Commands.Teams;
using Task_and_Team_Management_System.Enums;
using Task_and_Team_Management_System.Validators;
using FluentValidation;

namespace Task_and_Team_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TeamsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TeamsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [AuthorizeRole(UserRole.Admin)]
        public async Task<IActionResult> CreateTeam([FromBody] CreateTeamRequest request)
        {
            // Validate the request using FluentValidation
            var validator = new CreateTeamRequestValidator();
            var validationResult = await validator.ValidateAsync(request);
            
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(new { message = "Validation failed", errors });
            }

            // Convert to command
            var command = new CreateTeamCommand
            {
                Name = request.Name,
                Description = request.Description
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [AuthorizeRole(UserRole.Admin)]
        public async Task<IActionResult> UpdateTeam(int id, [FromBody] UpdateTeamCommand command)
        {
            if (id != command.Id)
                return BadRequest("ID mismatch");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [AuthorizeRole(UserRole.Admin)]
        public async Task<IActionResult> DeleteTeam(int id)
        {
            var command = new DeleteTeamCommand(id);
            var result = await _mediator.Send(command);

            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpPost("members")]
        [AuthorizeRole(UserRole.Admin, UserRole.Manager)]
        public async Task<IActionResult> AddTeamMember([FromBody] AddTeamMemberRequest request)
        {
            try
            {
                // Validate the request using FluentValidation
                var validator = new AddTeamMemberRequestValidator();
                var validationResult = await validator.ValidateAsync(request);
                
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return BadRequest(new { message = "Validation failed", errors });
                }

                // Convert to command
                var command = new AddTeamMemberCommand
                {
                    TeamId = request.TeamId,
                    UserId = request.UserId
                };

                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while adding team member", error = ex.Message });
            }
        }

        [HttpDelete("{teamId}/members/{userId}")]
        [AuthorizeRole(UserRole.Admin, UserRole.Manager)]
        public async Task<IActionResult> RemoveTeamMember(int teamId, int userId)
        {
            try
            {
                var command = new RemoveTeamMemberCommand { TeamId = teamId, UserId = userId };
                await _mediator.Send(command);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while removing team member", error = ex.Message });
            }
        }
    }
}
