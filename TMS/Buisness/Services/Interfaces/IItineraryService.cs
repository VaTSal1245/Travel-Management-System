using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.Data.Entities;

namespace TMS.Buisness.Services.Interfaces
{
    public interface IItineraryService
    {
        Task<object> AddItinerary(Itinerary itinerary);

        Task<object> GetItinerariesByRequest(int travelRequestId);

        Task<object> DeleteItinerary(int itineraryId);
    }
}
