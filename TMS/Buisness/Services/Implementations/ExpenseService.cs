using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.Buisness.DTOs;
using TMS.Buisness.Services.Interfaces;
using TMS.Data;
using TMS.Data.Entities;

namespace TMS.Buisness.Services.Implementations
{
    public class ExpenseService : IExpenseService
    {
        private readonly AppDbContext _appdbcontext;
        private readonly IAuditLogService _auditLogService;
        private readonly IConfiguration _configuration;

        public ExpenseService(AppDbContext appdbcontext, IAuditLogService auditLogService,IConfiguration configuration)
        {
            _appdbcontext = appdbcontext;
            _auditLogService = auditLogService;
            _configuration = configuration;
        }

        public async Task<object> SubmitExpense(int userId, ExpenseDTO dto)
        {
            try
            {
                var request = await _appdbcontext.TravelRequests
                    .FirstOrDefaultAsync(t => t.TravelRequestId == dto.TravelRequestId);

                if (request == null)
                    return "Travel request not found";

                if (request.UserId != userId)
                    return "You can submit expense only for your own request";

                if (request.Status != "Finance Approved")
                    return "Expense can be submitted only after finance approval";

                string? savedFilePath = null;

                if (dto.ProofFile != null && dto.ProofFile.Length > 0)
                {
                    var uploadFolder = _configuration["FileStorage:ExpenseProofPath"];

                    if (string.IsNullOrWhiteSpace(uploadFolder))
                        return "File storage path not configured";

                    if (!Directory.Exists(uploadFolder))
                    {
                        Directory.CreateDirectory(uploadFolder);
                    }

                    var extension = Path.GetExtension(dto.ProofFile.FileName);

                    var fileName = $"{Guid.NewGuid()}{extension}";

                    var fullPath = Path.Combine(uploadFolder, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await dto.ProofFile.CopyToAsync(stream);
                    }

                    savedFilePath = fullPath;
                }

                var expense = new Expense
                {
                    TravelRequestId = dto.TravelRequestId,
                    UserId = userId,
                    Category = dto.Category,
                    Amount = dto.Amount,
                    ProofFilePath = savedFilePath,
                    Status = "Submitted",
                    CreatedAt = DateTime.Now
                };

                _appdbcontext.Expenses.Add(expense);
                await _appdbcontext.SaveChangesAsync();

                return "Expense submitted successfully";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> GetMyExpenses(int userId)
        {
            try
            {
                var expenses = await _appdbcontext.Expenses
                    .Include(e => e.TravelRequest)
                    .Where(e => e.UserId == userId)
                    .OrderByDescending(e => e.CreatedAt)
                    .Select(e => new
                    {
                        e.ExpenseId,
                        e.TravelRequestId,
                        e.TravelRequest.Destination,
                        e.Category,
                        e.Amount,
                        e.ProofFilePath,
                        e.Status,
                        e.FinanceComment,
                        e.CreatedAt
                    })
                    .ToListAsync();

                return expenses;
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> GetExpensesByRequest(int travelRequestId)
        {
            try
            {
                var expenses = await _appdbcontext.Expenses
                    .Include(e => e.User)
                    .Include(e => e.TravelRequest)
                    .Where(e => e.TravelRequestId == travelRequestId)
                    .OrderByDescending(e => e.CreatedAt)
                    .Select(e => new
                    {
                        e.ExpenseId,
                        e.TravelRequestId,
                        EmployeeName = e.User.FirstName + " " + e.User.LastName,
                        e.TravelRequest.Destination,
                        e.Category,
                        e.Amount,
                        e.ProofFilePath,
                        e.Status,
                        e.FinanceComment,
                        e.CreatedAt
                    })
                    .ToListAsync();

                return expenses;
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> GetPendingExpenses()
        {
            try
            {
                var expenses = await _appdbcontext.Expenses
                    .Include(e => e.User)
                    .Include(e => e.TravelRequest)
                    .Where(e => e.Status == "Submitted")
                    .OrderByDescending(e => e.CreatedAt)
                    .Select(e => new
                    {
                        e.ExpenseId,
                        e.TravelRequestId,
                        EmployeeName = e.User.FirstName + " " + e.User.LastName,
                        e.TravelRequest.Destination,
                        e.Category,
                        e.Amount,
                        e.ProofFilePath,
                        e.Status,
                        e.CreatedAt
                    })
                    .ToListAsync();

                return expenses;
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> ApproveExpense(int expenseId, int financeUserId, ExpenseDTO dto)
        {
            try
            {
                var expense = await _appdbcontext.Expenses
                    .FirstOrDefaultAsync(e => e.ExpenseId == expenseId);

                if (expense == null)
                    return "Expense not found";

                if (expense.Status != "Submitted")
                    return "Expense is not pending for approval";

                expense.Status = "Approved";
                expense.FinanceComment = dto.FinanceComment;

                await _appdbcontext.SaveChangesAsync();
                await _auditLogService.AddLog(financeUserId,"Approved expense","Expense",expense.ExpenseId);
                return "Expense approved successfully";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> RejectExpense(int expenseId, int financeUserId, ExpenseDTO dto)
        {
            try
            {
                var expense = await _appdbcontext.Expenses
                    .FirstOrDefaultAsync(e => e.ExpenseId == expenseId);

                if (expense == null)
                    return "Expense not found";

                if (expense.Status != "Submitted")
                    return "Expense is not pending for approval";

                expense.Status = "Rejected";
                expense.FinanceComment = dto.FinanceComment;

                await _appdbcontext.SaveChangesAsync();
                await _auditLogService.AddLog(financeUserId,"Rejected expense","Expense",expense.ExpenseId);
                return "Expense rejected successfully";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> MarkReimbursed(int expenseId, int financeUserId)
        {
            try
            {
                var expense = await _appdbcontext.Expenses
                    .FirstOrDefaultAsync(e => e.ExpenseId == expenseId);

                if (expense == null)
                    return "Expense not found";

                if (expense.Status != "Approved")
                    return "Only approved expense can be reimbursed";

                expense.Status = "Reimbursed";

                await _appdbcontext.SaveChangesAsync();
                await _auditLogService.AddLog(financeUserId,"Marked expense as reimbursed","Expense",expense.ExpenseId);
                return "Expense marked as reimbursed";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }
    }
}