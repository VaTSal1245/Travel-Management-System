using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMS.Buisness.DTOs;
using TMS.Buisness.Services.Interfaces;

namespace TMS.Controllers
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
        public async Task<IActionResult> Login(LoginDTO loginDTO)
        {
            var result = await _authService.Login(loginDTO);

            if (result == null)
            {
                return Unauthorized("Invalid email or password");
            }
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]    
        [HttpPost("register")]
        public async Task<IActionResult> Register(UserDTO userDto)
        {
            var result = await _authService.Register(userDto);

            if (result.ToString() == "Email already exists" ||
                result.ToString() == "Password is required" ||
                result.ToString() == "Invalid role" ||
                result.ToString() == "Invalid department")
                return BadRequest(result);

            if (result.ToString()!.StartsWith("Error:"))
                return BadRequest(result);

            return Ok(result);
        }
    }
}
