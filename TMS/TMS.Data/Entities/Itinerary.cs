using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMS.Data.Entities
{
    public class Itinerary
    {
        [Key]
        public int ItineraryId { get; set; }

        public int TravelRequestId { get; set; }

        public TravelRequest? TravelRequest { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        public DateTime DateTime { get; set; }

        public string? Notes { get; set; }
    }
}
