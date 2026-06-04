using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMS.Buisness.Services.Interfaces;
using TMS.Data.Entities;

namespace TMS.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentsController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetDepartments()
        {
            var result = await _departmentService.GetDepartments();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddDepartment(Department department)
        {
            var result = await _departmentService.AddDepartment(department);

            if (result.ToString() == "Department already exists")
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("{departmentId}")]
        public async Task<IActionResult> UpdateDepartment(int departmentId, Department department)
        {
            var result = await _departmentService.UpdateDepartment(departmentId, department);

            if (result.ToString() == "Department not found")
                return NotFound(result);

            return Ok(result);
        }

        [HttpPut("assign-manager/{departmentId}/{managerId}")]
        public async Task<IActionResult> AssignManager(int departmentId, int managerId)
        {
            var result = await _departmentService.AssignManager(departmentId, managerId);

            if (result.ToString() == "Department not found" ||
                result.ToString() == "Manager not found")
                return NotFound(result);

            if (result.ToString() == "Selected user is not a manager")
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("policies")]
        public async Task<IActionResult> GetPolicies()
        {
            var result = await _departmentService.GetPolicies();
            return Ok(result);
        }

        [HttpPost("policy")]
        public async Task<IActionResult> SavePolicy(TravelPolicy policy)
        {
            var result = await _departmentService.SavePolicy(policy);

            if (result.ToString() == "Department not found")
                return NotFound(result);

            return Ok(result);
        }
    }
}
