using Microsoft.AspNetCore.Mvc;
using Task_and_Team_Management_System.DTOs;
using Task_and_Team_Management_System.Services;
using Task_and_Team_Management_System.Validators;
using FluentValidation;

namespace Task_and_Team_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            try
            {
                // Validate the request using FluentValidation
                var validator = new LoginRequestValidator();
                var validationResult = await validator.ValidateAsync(request);
                
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return BadRequest(new { message = "Validation failed", errors });
                }

                var response = await _authService.LoginAsync(request);
                
                if (response == null)
                {
                    return Unauthorized(new { message = "Invalid email or password" });
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred during login", error = ex.Message });
            }
        }
    }
}
