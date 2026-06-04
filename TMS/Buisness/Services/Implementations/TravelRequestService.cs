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
    public class TravelRequestService : ITravelRequestService
    {
        private readonly AppDbContext _appdbcontext;
        private readonly IAuditLogService _auditLogService;

        public TravelRequestService(AppDbContext appdbcontext, IAuditLogService auditLogService)
        {
            _appdbcontext = appdbcontext;
            _auditLogService = auditLogService;
        }

        public async Task<object> CreateDraft(int userId, TravelRequestDTO dto)
        {
            try
            {
                var user = await _appdbcontext.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.UserId == userId);

                if (user == null)
                    return "User not found";

                var policy = await _appdbcontext.TravelPolicies
                    .FirstOrDefaultAsync(p => p.DepartmentId == user.DepartmentId && p.IsActive);

                bool isViolation = false;
                string? violationReason = null;

                if (policy != null && dto.EstimatedBudget > policy.MaxBudget)
                {
                    isViolation = true;
                    violationReason = "Estimated budget exceeds department policy limit";
                }

                var request = new TravelRequest
                {
                    UserId = user.UserId,
                    DepartmentId = user.DepartmentId,
                    Destination = dto.Destination,
                    StartDate = dto.StartDate,
                    EndDate = dto.EndDate,
                    Purpose = dto.Purpose,
                    EstimatedBudget = dto.EstimatedBudget,
                    Status = "Draft",
                    IsPolicyViolated = isViolation,
                    PolicyViolationReason = violationReason,
                    CreatedAt = DateTime.Now
                };

                _appdbcontext.TravelRequests.Add(request);
                await _appdbcontext.SaveChangesAsync();
                await _auditLogService.AddLog(user.UserId,"Created travel request draft","TravelRequest",request.TravelRequestId);
                return "Draft created successfully";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> SubmitRequest(int userId, TravelRequestDTO dto)
        {
            try
            {
                var user = await _appdbcontext.Users
                    .Include(u => u.Role)
                    .Include(u => u.Department)
                    .FirstOrDefaultAsync(u => u.UserId == userId);

                if (user == null)
                    return "User not found";

                var policy = await _appdbcontext.TravelPolicies
                    .FirstOrDefaultAsync(p => p.DepartmentId == user.DepartmentId && p.IsActive);

                bool isViolation = false;
                string? violationReason = null;

                if (policy != null && dto.EstimatedBudget > policy.MaxBudget)
                {
                    isViolation = true;
                    violationReason = "Estimated budget exceeds department policy limit";
                }

                string status;

                if (user.Role.RoleName == "Manager")
                {
                    status = "Pending Finance Approval";
                }
                else
                {
                    status = "Pending Manager Approval";
                }

                var request = new TravelRequest
                {
                    UserId = user.UserId,
                    DepartmentId = user.DepartmentId,
                    Destination = dto.Destination,
                    StartDate = dto.StartDate,
                    EndDate = dto.EndDate,
                    Purpose = dto.Purpose,
                    EstimatedBudget = dto.EstimatedBudget,
                    Status = status,
                    IsPolicyViolated = isViolation,
                    PolicyViolationReason = violationReason,
                    CreatedAt = DateTime.Now
                };

                _appdbcontext.TravelRequests.Add(request);
                await _appdbcontext.SaveChangesAsync();
                await _auditLogService.AddLog(user.UserId,"Submitted travel request","TravelRequest",request.TravelRequestId);
                return "Request submitted successfully";

            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> GetMyRequests(int userId)
        {
            try
            {
                var requests = await _appdbcontext.TravelRequests
                    .Include(t => t.User)
                    .Include(t => t.Department)
                    .Where(t => t.UserId == userId)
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

        public async Task<object> GetRequestById(int requestId)
        {
            try
            {
                var request = await _appdbcontext.TravelRequests
                    .Include(t => t.User)
                    .Include(t => t.Department)
                    .Where(t => t.TravelRequestId == requestId)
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
                    .FirstOrDefaultAsync();

                if (request == null)
                    return "Request not found";

                return request;
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> UpdateDraft(int requestId, TravelRequestDTO dto)
        {
            try
            {
                var request = await _appdbcontext.TravelRequests
                    .FirstOrDefaultAsync(t => t.TravelRequestId == requestId);

                if (request == null)
                    return "Request not found";

                if (request.Status != "Draft")
                    return "Only draft request can be updated";

                var policy = await _appdbcontext.TravelPolicies
                    .FirstOrDefaultAsync(p => p.DepartmentId == request.DepartmentId && p.IsActive);

                request.Destination = dto.Destination;
                request.StartDate = dto.StartDate;
                request.EndDate = dto.EndDate;
                request.Purpose = dto.Purpose;
                request.EstimatedBudget = dto.EstimatedBudget;

                request.IsPolicyViolated = false;
                request.PolicyViolationReason = null;

                if (policy != null && dto.EstimatedBudget > policy.MaxBudget)
                {
                    request.IsPolicyViolated = true;
                    request.PolicyViolationReason = "Estimated budget exceeds department policy limit";
                }

                await _appdbcontext.SaveChangesAsync();

                return "Draft updated successfully";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }
    }
}

