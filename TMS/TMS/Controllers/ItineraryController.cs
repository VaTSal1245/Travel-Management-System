using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMS.Buisness.Services.Interfaces;
using TMS.Data.Entities;

namespace TMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItinerariesController : ControllerBase
    {
        private readonly IItineraryService _itineraryService;

        public ItinerariesController(IItineraryService itineraryService)
        {
            _itineraryService = itineraryService;
        }

        [Authorize(Roles = "Employee,Manager")]
        [HttpPost]
        public async Task<IActionResult> AddItinerary(Itinerary itinerary)
        {
            var result = await _itineraryService.AddItinerary(itinerary);

            if (result.ToString() == "Travel request not found")
                return NotFound(result);

            if (result.ToString() == "Itinerary can be added only after finance approval")
                return BadRequest(result);

            return Ok(result);
        }

        [Authorize(Roles = "Employee,Manager,Finance")]
        [HttpGet("request/{travelRequestId}")]
        public async Task<IActionResult> GetItinerariesByRequest(int travelRequestId)
        {
            var result = await _itineraryService.GetItinerariesByRequest(travelRequestId);
            return Ok(result);
        }

        [Authorize(Roles = "Employee,Manager")]
        [HttpDelete("{itineraryId}")]
        public async Task<IActionResult> DeleteItinerary(int itineraryId)
        {
            var result = await _itineraryService.DeleteItinerary(itineraryId);

            if (result.ToString() == "Itinerary not found")
                return NotFound(result);

            return Ok(result);
        }
    }
}
