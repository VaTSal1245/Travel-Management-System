using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.Buisness.DTOs;

namespace TMS.Buisness.Services.Interfaces
{
    public interface ITravelRequestService
    {
        Task<object> CreateDraft(int userId, TravelRequestDTO dto);

        Task<object> SubmitRequest(int userId, TravelRequestDTO dto);

        Task<object> GetMyRequests(int userId);

        Task<object> GetRequestById(int requestId);

        Task<object> UpdateDraft(int requestId, TravelRequestDTO dto);
    }
}
