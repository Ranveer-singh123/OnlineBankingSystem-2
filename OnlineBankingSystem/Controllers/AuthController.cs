using Microsoft.AspNetCore.Mvc;
using OnlineBankingSystem.DTOs.Authentication;
using OnlineBankingSystem.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace OnlineBankingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        // ==========================================
        // REGISTER
        // ==========================================
        [HttpPost("register")]
        public async Task<IActionResult> Register(
            RegisterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response =
                await _authService.Register(dto);

            return Ok(response);
        }

        // ==========================================
        // LOGIN
        // ==========================================
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response =
                await _authService.Login(dto);

            return Ok(response);
        }
        // =========================================================
        // GET CURRENT LOGGED-IN USER
        // =========================================================
        [Authorize]
        [HttpGet("me")]
        public IActionResult GetCurrentUser()
        {
            // Get User ID from JWT
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier);

            // Get Username from JWT
            var userNameClaim =
                User.FindFirst(ClaimTypes.Name);

            // Get Role from JWT
            var roleClaim =
                User.FindFirst(ClaimTypes.Role);

            // Check if User ID is missing
            if (userIdClaim == null)
            {
                return Unauthorized();
            }

            // Convert User ID from string to int
            var userId =
                int.Parse(userIdClaim.Value);

            // Create response
            var response = new CurrentUserDto
            {
                UserId = userId,
                UserName = userNameClaim?.Value ?? "",
                Role = roleClaim?.Value ?? ""
            };

            return Ok(response);
        }
    }
}
