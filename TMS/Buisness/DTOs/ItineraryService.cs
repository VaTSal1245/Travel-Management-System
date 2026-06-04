using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.Buisness.Services.Interfaces;
using TMS.Data;
using TMS.Data.Entities;

namespace TMS.Buisness.DTOs
{
    public class ItineraryService : IItineraryService
    {
        private readonly AppDbContext _context;

        public ItineraryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<object> AddItinerary(Itinerary itinerary)
        {
            try
            {
                var request = await _context.TravelRequests
                    .FirstOrDefaultAsync(t => t.TravelRequestId == itinerary.TravelRequestId);

                if (request == null)
                    return "Travel request not found";

                if (request.Status != "Finance Approved")
                    return "Itinerary can be added only after finance approval";

                var newItinerary = new Itinerary
                {
                    TravelRequestId = itinerary.TravelRequestId,
                    Title = itinerary.Title,
                    Location = itinerary.Location,
                    DateTime = itinerary.DateTime,
                    Notes = itinerary.Notes
                };

                _context.Itineraries.Add(newItinerary);
                await _context.SaveChangesAsync();

                return "Itinerary added successfully";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> GetItinerariesByRequest(int travelRequestId)
        {
            try
            {
                var itineraries = await _context.Itineraries
                    .Where(i => i.TravelRequestId == travelRequestId)
                    .OrderBy(i => i.DateTime)
                    .Select(i => new
                    {
                        i.ItineraryId,
                        i.TravelRequestId,
                        i.Title,
                        i.Location,
                        i.DateTime,
                        i.Notes
                    })
                    .ToListAsync();

                return itineraries;
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> DeleteItinerary(int itineraryId)
        {
            try
            {
                var itinerary = await _context.Itineraries
                    .FirstOrDefaultAsync(i => i.ItineraryId == itineraryId);

                if (itinerary == null)
                    return "Itinerary not found";

                _context.Itineraries.Remove(itinerary);
                await _context.SaveChangesAsync();

                return "Itinerary deleted successfully";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }
    }
}
