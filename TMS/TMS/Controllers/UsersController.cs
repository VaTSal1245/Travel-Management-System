using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMS.Buisness.DTOs;
using TMS.Buisness.Services.Interfaces;

namespace TMS.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var result = await _userService.GetAllUsers();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var result = await _userService.GetUserById(id);

            if (result.ToString() == "User not found")
                return NotFound(result);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(UserDTO userDto)
        {
            var result = await _userService.CreateUser(userDto);

            if (result.ToString() == "Email already exists" ||
                result.ToString() == "Password is required")
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UserDTO userDto)
        {
            var result = await _userService.UpdateUser(id, userDto);

            if (result.ToString() == "User not found")
                return NotFound(result);

            if (result.ToString() == "Email already exists")
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("change-status/{id}")]
        public async Task<IActionResult> ChangeUserStatus(int id)
        {
            var result = await _userService.ChangeUserStatus(id);

            if (result.ToString() == "User not found")
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("roles")]
        public async Task<IActionResult> GetRoles()
        {
            var result = await _userService.GetRoles();
            return Ok(result);
        }

        [HttpGet("departments")]
        public async Task<IActionResult> GetDepartments()
        {
            var result = await _userService.GetDepartments();
            return Ok(result);
        }
    }

}