using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMS.Buisness.DTOs;
using TMS.Buisness.Services.Interfaces;

namespace TMS.Controllers
{
    [Authorize(Roles = "Employee,Manager")]
    [Route("api/[controller]")]
    [ApiController]
    public class TravelRequestsController : ControllerBase
    {
        private readonly ITravelRequestService _travelRequestService;

        public TravelRequestsController(ITravelRequestService travelRequestService)
        {
            _travelRequestService = travelRequestService;
        }

        [HttpPost("draft/{userId}")]
        public async Task<IActionResult> CreateDraft(int userId, TravelRequestDTO dto)
        {
            var result = await _travelRequestService.CreateDraft(userId, dto);
            return Ok(result);
        }

        [HttpPost("submit/{userId}")]
        public async Task<IActionResult> SubmitRequest(int userId, TravelRequestDTO dto)
        {
            var result = await _travelRequestService.SubmitRequest(userId, dto);
            return Ok(result);
        }

        [HttpGet("my/{userId}")]
        public async Task<IActionResult> GetMyRequests(int userId)
        {
            var result = await _travelRequestService.GetMyRequests(userId);
            return Ok(result);
        }

        [HttpGet("{requestId}")]
        public async Task<IActionResult> GetRequestById(int requestId)
        {
            var result = await _travelRequestService.GetRequestById(requestId);

            if (result.ToString() == "Request not found")
                return NotFound(result);

            return Ok(result);
        }

        [HttpPut("draft/{requestId}")]
        public async Task<IActionResult> UpdateDraft(int requestId, TravelRequestDTO dto)
        {
            var result = await _travelRequestService.UpdateDraft(requestId, dto);

            if (result.ToString() == "Request not found")
                return NotFound(result);

            if (result.ToString() == "Only draft request can be updated")
                return BadRequest(result);

            return Ok(result);
        }
    }
}
