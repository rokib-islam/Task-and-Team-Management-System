using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Task_and_Team_Management_System.Attributes;
using Task_and_Team_Management_System.CQRS.Commands.Tasks;
using Task_and_Team_Management_System.CQRS.Queries.Tasks;
using Task_and_Team_Management_System.Enums;
using Task_and_Team_Management_System.Services;
using Task_and_Team_Management_System.Validators;
using FluentValidation;

namespace Task_and_Team_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUserService;

        public TasksController(IMediator mediator, ICurrentUserService currentUserService)
        {
            _mediator = mediator;
            _currentUserService = currentUserService;
        }

        [HttpGet("all-tasks")]
        [AuthorizeRole(UserRole.Admin, UserRole.Manager)]
        public async Task<IActionResult> GetAllTasks([FromQuery] GetTasksQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost]
        [AuthorizeRole(UserRole.Manager)]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequest request)
        {
            // Validate the request using FluentValidation
            var validator = new CreateTaskRequestValidator();
            var validationResult = await validator.ValidateAsync(request);
            
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(new { message = "Validation failed", errors });
            }

            // Convert to command
            var command = new CreateTaskCommand
            {
                Title = request.Title,
                Description = request.Description,
                Status = request.Status,
                AssignedToId = request.AssignedToId,
                TeamId = request.TeamId,
                DueDate = request.DueDate
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [AuthorizeRole(UserRole.Manager)]
        public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskRequest request)
        {
            try
            {
                // Validate the request using FluentValidation
                var validator = new UpdateTaskRequestValidator();
                var validationResult = await validator.ValidateAsync(request);
                
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return BadRequest(new { message = "Validation failed", errors });
                }

                // Convert to command using ID from URL
                var command = new UpdateTaskCommand
                {
                    Id = id,
                    Title = request.Title,
                    Description = request.Description,
                    Status = request.Status,
                    AssignedToId = request.AssignedToId,
                    TeamId = request.TeamId,
                    DueDate = request.DueDate
                };

                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating task", error = ex.Message });
            }
        }

        [HttpPatch("status-update")]
        [AuthorizeRole(UserRole.Employee)]
        public async Task<IActionResult> UpdateTaskStatus([FromBody] UpdateTaskStatusCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [AuthorizeRole(UserRole.Admin, UserRole.Manager)]
        public async Task<IActionResult> DeleteTask(int id)
        {
            return NoContent();
        }

        [HttpGet("my-tasks-list")]
        public async Task<IActionResult> GetMyTasks([FromQuery] GetTasksQuery query)
        {
            var userId = _currentUserService.GetUserId();
            if (!userId.HasValue)
                return Unauthorized();

            query.AssignedToId = userId.Value;
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
