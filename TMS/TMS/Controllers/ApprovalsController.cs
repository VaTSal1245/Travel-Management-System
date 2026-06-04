using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMS.Buisness.DTOs;
using TMS.Buisness.Services.Interfaces;

namespace TMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApprovalsController : ControllerBase
    {
        private readonly IApprovalService _approvalService;

        public ApprovalsController(IApprovalService approvalService)
        {
            _approvalService = approvalService;
        }

        [Authorize(Roles = "Manager")]
        [HttpGet("manager/pending/{managerId}")]
        public async Task<IActionResult> GetManagerPendingRequests(int managerId)
        {
            var result = await _approvalService.GetManagerPendingRequests(managerId);
            return Ok(result);
        }

        [Authorize(Roles = "Manager")]
        [HttpPut("manager/approve/{requestId}/{managerId}")]
        public async Task<IActionResult> ManagerApprove(int requestId, int managerId, TravelRequestDTO dto)
        {
            var result = await _approvalService.ManagerApprove(requestId, managerId, dto);

            if (result.ToString() == "Request not found")
                return NotFound(result);

            if (result.ToString() == "Request is not pending for manager approval" ||
                result.ToString() == "Manager cannot approve own request" ||
                result.ToString() == "This request does not belong to your department")
                return BadRequest(result);

            return Ok(result);
        }

        [Authorize(Roles = "Manager")]
        [HttpPut("manager/reject/{requestId}/{managerId}")]
        public async Task<IActionResult> ManagerReject(int requestId, int managerId, TravelRequestDTO dto)
        {
            var result = await _approvalService.ManagerReject(requestId, managerId, dto);

            if (result.ToString() == "Request not found")
                return NotFound(result);

            if (result.ToString() == "Request is not pending for manager approval" ||
                result.ToString() == "Manager cannot reject own request" ||
                result.ToString() == "This request does not belong to your department")
                return BadRequest(result);

            return Ok(result);
        }

        [Authorize(Roles = "Finance")]
        [HttpGet("finance/pending")]
        public async Task<IActionResult> GetFinancePendingRequests()
        {
            var result = await _approvalService.GetFinancePendingRequests();
            return Ok(result);
        }

        [Authorize(Roles = "Finance")]
        [HttpPut("finance/approve/{requestId}/{financeUserId}")]
        public async Task<IActionResult> FinanceApprove(int requestId, int financeUserId, TravelRequestDTO dto)
        {
            var result = await _approvalService.FinanceApprove(requestId, financeUserId, dto);

            if (result.ToString() == "Request not found")
                return NotFound(result);

            if (result.ToString() == "Request is not pending for finance approval")
                return BadRequest(result);

            return Ok(result);
        }

        [Authorize(Roles = "Finance")]
        [HttpPut("finance/reject/{requestId}/{financeUserId}")]
        public async Task<IActionResult> FinanceReject(int requestId, int financeUserId, TravelRequestDTO dto)
        {
            var result = await _approvalService.FinanceReject(requestId, financeUserId, dto);

            if (result.ToString() == "Request not found")
                return NotFound(result);

            if (result.ToString() == "Request is not pending for finance approval")
                return BadRequest(result);

            return Ok(result);
        }
    }
}
