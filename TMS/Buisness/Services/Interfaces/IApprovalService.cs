using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.Buisness.DTOs;

namespace TMS.Buisness.Services.Interfaces
{
    public interface IApprovalService
    {
        Task<object> GetManagerPendingRequests(int managerId);

        Task<object> ManagerApprove(int requestId, int managerId, TravelRequestDTO dto);

        Task<object> ManagerReject(int requestId, int managerId, TravelRequestDTO dto);

        Task<object> GetFinancePendingRequests();

        Task<object> FinanceApprove(int requestId, int financeUserId, TravelRequestDTO dto);

        Task<object> FinanceReject(int requestId, int financeUserId, TravelRequestDTO dto);
    }
}
