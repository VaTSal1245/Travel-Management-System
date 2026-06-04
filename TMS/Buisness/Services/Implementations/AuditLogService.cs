using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.Buisness.Services.Interfaces;
using TMS.Data;
using TMS.Data.Entities;

namespace TMS.Buisness.Services.Implementations
{
    public class AuditLogService : IAuditLogService
    {
        private readonly AppDbContext _appdbcontext;

        public AuditLogService(AppDbContext appdbcontext)
        {
            _appdbcontext = appdbcontext;
        }

        public async Task<object> AddLog(int? userId, string action, string entityName, int entityId)
        {
            try
            {
                var log = new AuditLog
                {
                    UserId = userId,
                    Action = action,
                    EntityName = entityName,
                    EntityId = entityId,
                    CreatedAt = DateTime.Now
                };

                _appdbcontext.AuditLogs.Add(log);
                await _appdbcontext.SaveChangesAsync();

                return "Audit log added";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> GetAllLogs()
        {
            try
            {
                var logs = await _appdbcontext.AuditLogs
                    .Include(a => a.User)
                    .OrderByDescending(a => a.CreatedAt)
                    .Select(a => new
                    {
                        a.AuditLogId,
                        UserName = a.User != null ? a.User.FirstName + " " + a.User.LastName : "System",
                        a.Action,
                        a.EntityName,
                        a.EntityId,
                        a.CreatedAt
                    })
                    .ToListAsync();

                return logs;
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }
    }
}
