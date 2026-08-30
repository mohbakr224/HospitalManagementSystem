using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        [EnableRateLimiting("Login")]
        public async Task<ActionResult<string>> Login(
            [FromBody] LoginRequestDTO requestDTO)
        {
            string? token = await _authService.Login(requestDTO);

            if (token == null)
            {
                return Unauthorized(new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Login Failed",
                    Detail = "Invalid email or password."
                });
            }

            return Ok(token);
        }
    }
}