using Microsoft.AspNetCore.Mvc;
using WebApi.Services.AuthService;
using WebApi.DTOs.Request.UserRequestDto;
using WebApi.DTOs.Response.UserResponseDto;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] UserRequestRegisterDto registrationDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _authService.Register(registrationDto);
            if (user == null) return BadRequest("User already exists");

            return CreatedAtAction(nameof(Login), new { id = user.Id }, user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserRequestLoginDto loginDto)
        {
            var user = await _authService.Login(loginDto);
            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }
    }
}
