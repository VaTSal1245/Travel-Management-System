using Microsoft.EntityFrameworkCore;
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
    public class ApprovalService : IApprovalService
    {
        private readonly AppDbContext _appdbcontext;
        private readonly IAuditLogService _auditLogService;

        public ApprovalService(AppDbContext appdbcontext, IAuditLogService auditLogService)
        {
            _appdbcontext = appdbcontext;
            _auditLogService = auditLogService;
        }

        public async Task<object> GetManagerPendingRequests(int managerId)
        {
            try
            {
                var manager = await _appdbcontext.Users
                    .FirstOrDefaultAsync(u => u.UserId == managerId);

                if (manager == null)
                    return "Manager not found";

                var departments = await _appdbcontext.Departments
                    .Where(d => d.ManagerId == managerId)
                    .Select(d => d.DepartmentId)
                    .ToListAsync();

                var requests = await _appdbcontext.TravelRequests
                    .Include(t => t.User)
                    .Include(t => t.Department)
                    .Where(t =>
                        departments.Contains(t.DepartmentId) &&
                        t.Status == "Pending Manager Approval" &&
                        t.UserId != managerId)
                    .OrderByDescending(t => t.CreatedAt)
                    .Select(t => new
                    {
                        t.TravelRequestId,
                        EmployeeName = t.User.FirstName + " " + t.User.LastName,
                        DepartmentName = t.Department.DepartmentName,
                        t.Destination,
                        t.StartDate,
                        t.EndDate,
                        t.Purpose,
                        t.EstimatedBudget,
                        t.Status,
                        t.IsPolicyViolated,
                        t.PolicyViolationReason,
                        t.CreatedAt
                    })
                    .ToListAsync();

                return requests;
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> ManagerApprove(int requestId, int managerId, TravelRequestDTO dto)
        {
            try
            {
                var request = await _appdbcontext.TravelRequests
                    .Include(t => t.Department)
                    .FirstOrDefaultAsync(t => t.TravelRequestId == requestId);

                if (request == null)
                    return "Request not found";

                if (request.Status != "Pending Manager Approval")
                    return "Request is not pending for manager approval";

                if (request.UserId == managerId)
                    return "Manager cannot approve own request";

                if (request.Department.ManagerId != managerId)
                    return "This request does not belong to your department";

                request.Status = "Pending Finance Approval";

                var approval = new TravelApproval
                {
                    TravelRequestId = request.TravelRequestId,
                    ApproverId = managerId,
                    Action = "Manager Approved",
                    Comment = dto.Comment,
                    ActionDate = DateTime.Now
                };

                _appdbcontext.TravelApprovals.Add(approval);
                await _appdbcontext.SaveChangesAsync();
                await _auditLogService.AddLog(managerId,"Manager approved travel request",
                        "TravelRequest",
                        request.TravelRequestId
                );
                return "Request approved by manager";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> ManagerReject(int requestId, int managerId, TravelRequestDTO dto)
        {
            try
            {
                var request = await _appdbcontext.TravelRequests
                    .Include(t => t.Department)
                    .FirstOrDefaultAsync(t => t.TravelRequestId == requestId);

                if (request == null)
                    return "Request not found";

                if (request.Status != "Pending Manager Approval")
                    return "Request is not pending for manager approval";

                if (request.UserId == managerId)
                    return "Manager cannot reject own request";

                if (request.Department.ManagerId != managerId)
                    return "This request does not belong to your department";

                request.Status = "Manager Rejected";

                var approval = new TravelApproval
                {
                    TravelRequestId = request.TravelRequestId,
                    ApproverId = managerId,
                    Action = "Manager Rejected",
                    Comment = dto.Comment,
                    ActionDate = DateTime.Now
                };

                _appdbcontext.TravelApprovals.Add(approval);
                await _appdbcontext.SaveChangesAsync();
                await _auditLogService.AddLog(managerId,"Manager rejected travel request","TravelRequest",request.TravelRequestId);
                return "Request rejected by manager";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> GetFinancePendingRequests()
        {
            try
            {
                var requests = await _appdbcontext.TravelRequests
                    .Include(t => t.User)
                    .Include(t => t.Department)
                    .Where(t => t.Status == "Pending Finance Approval")
                    .OrderByDescending(t => t.CreatedAt)
                    .Select(t => new
                    {
                        t.TravelRequestId,
                        EmployeeName = t.User.FirstName + " " + t.User.LastName,
                        DepartmentName = t.Department.DepartmentName,
                        t.Destination,
                        t.StartDate,
                        t.EndDate,
                        t.Purpose,
                        t.EstimatedBudget,
                        t.Status,
                        t.IsPolicyViolated,
                        t.PolicyViolationReason,
                        t.CreatedAt
                    })
                    .ToListAsync();

                return requests;
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> FinanceApprove(int requestId, int financeUserId, TravelRequestDTO dto)
        {
            try
            {
                var request = await _appdbcontext.TravelRequests
                    .FirstOrDefaultAsync(t => t.TravelRequestId == requestId);

                if (request == null)
                    return "Request not found";

                if (request.Status != "Pending Finance Approval")
                    return "Request is not pending for finance approval";

                request.Status = "Finance Approved";

                var approval = new TravelApproval
                {
                    TravelRequestId = request.TravelRequestId,
                    ApproverId = financeUserId,
                    Action = "Finance Approved",
                    Comment = dto.Comment,
                    ActionDate = DateTime.Now
                };

                _appdbcontext.TravelApprovals.Add(approval);
                await _appdbcontext.SaveChangesAsync();
                await _auditLogService.AddLog(financeUserId,"Finance approved travel request","TravelRequest",request.TravelRequestId);
                return "Request approved by finance";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> FinanceReject(int requestId, int financeUserId, TravelRequestDTO dto)
        {
            try
            {
                var request = await _appdbcontext.TravelRequests
                    .FirstOrDefaultAsync(t => t.TravelRequestId == requestId);

                if (request == null)
                    return "Request not found";

                if (request.Status != "Pending Finance Approval")
                    return "Request is not pending for finance approval";

                request.Status = "Finance Rejected";

                var approval = new TravelApproval
                {
                    TravelRequestId = request.TravelRequestId,
                    ApproverId = financeUserId,
                    Action = "Finance Rejected",
                    Comment = dto.Comment,
                    ActionDate = DateTime.Now
                };

                _appdbcontext.TravelApprovals.Add(approval);
                await _appdbcontext.SaveChangesAsync();
                await _auditLogService.AddLog(
    financeUserId,
    "Finance rejected travel request",
    "TravelRequest",
    request.TravelRequestId
);
                return "Request rejected by finance";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }
    }
}
