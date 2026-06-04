using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMS.Buisness.DTOs;
using TMS.Buisness.Services.Interfaces;

namespace TMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpensesController : ControllerBase
    {
        private readonly IExpenseService _expenseService;

        public ExpensesController(IExpenseService expenseService)
        {
            _expenseService = expenseService;
        }

        [Authorize(Roles = "Employee,Manager")]
        [Authorize(Roles = "Employee,Manager")]
        [HttpPost("submit/{userId}")]
        public async Task<IActionResult> SubmitExpense(int userId, [FromForm] ExpenseDTO dto)
        {
            var result = await _expenseService.SubmitExpense(userId, dto);

            if (result.ToString() == "Travel request not found")
                return NotFound(result);

            if (result.ToString() == "You can submit expense only for your own request" ||
                result.ToString() == "Expense can be submitted only after finance approval" ||
                result.ToString() == "File storage path not configured")
                return BadRequest(result);

            return Ok(result);
        }

        [Authorize(Roles = "Employee,Manager")]
        [HttpGet("my/{userId}")]
        public async Task<IActionResult> GetMyExpenses(int userId)
        {
            var result = await _expenseService.GetMyExpenses(userId);
            return Ok(result);
        }

        [HttpGet("request/{travelRequestId}")]
        public async Task<IActionResult> GetExpensesByRequest(int travelRequestId)
        {
            var result = await _expenseService.GetExpensesByRequest(travelRequestId);
            return Ok(result);
        }

        [Authorize(Roles = "Finance")]
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingExpenses()
        {
            var result = await _expenseService.GetPendingExpenses();
            return Ok(result);
        }

        [Authorize(Roles = "Finance")]
        [HttpPut("approve/{expenseId}/{financeUserId}")]
        public async Task<IActionResult> ApproveExpense(int expenseId, int financeUserId, ExpenseDTO dto)
        {
            var result = await _expenseService.ApproveExpense(expenseId, financeUserId, dto);

            if (result.ToString() == "Expense not found")
                return NotFound(result);

            if (result.ToString() == "Expense is not pending for approval")
                return BadRequest(result);

            return Ok(result);
        }

        [Authorize(Roles = "Finance")]
        [HttpPut("reject/{expenseId}/{financeUserId}")]
        public async Task<IActionResult> RejectExpense(int expenseId, int financeUserId, ExpenseDTO dto)
        {
            var result = await _expenseService.RejectExpense(expenseId, financeUserId, dto);

            if (result.ToString() == "Expense not found")
                return NotFound(result);

            if (result.ToString() == "Expense is not pending for approval")
                return BadRequest(result);

            return Ok(result);
        }

        [Authorize(Roles = "Finance")]
        [HttpPut("reimburse/{expenseId}/{financeUserId}")]
        public async Task<IActionResult> MarkReimbursed(int expenseId, int financeUserId)
        {
            var result = await _expenseService.MarkReimbursed(expenseId, financeUserId);

            if (result.ToString() == "Expense not found")
                return NotFound(result);

            if (result.ToString() == "Only approved expense can be reimbursed")
                return BadRequest(result);

            return Ok(result);
        }
    }
}
