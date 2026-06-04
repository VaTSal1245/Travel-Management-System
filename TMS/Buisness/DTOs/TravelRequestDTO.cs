using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMS.Buisness.DTOs
{
    public class TravelRequestDTO
    {
        public int TravelRequestId { get; set; }
        public string Destination { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string Purpose { get; set; } = string.Empty;
        public decimal EstimatedBudget { get; set; }
        public string? Comment { get; set; }
    }
}
