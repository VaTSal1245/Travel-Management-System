using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMS.Buisness.Services.Interfaces
{
    public interface IAuditLogService
    {
        Task<object> AddLog(int? userId, string action, string entityName, int entityId);
        Task<object> GetAllLogs();
    }
}
