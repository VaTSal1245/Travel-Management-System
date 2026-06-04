using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMS.Data.Entities
{
    public class TravelRequest
    {
        [Key]
        public int TravelRequestId { get; set; }

        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public int DepartmentId { get; set; }

        public Department Department { get; set; } = null!;

        [Required]
        public string Destination { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        [Required]
        public string Purpose { get; set; } = string.Empty;

        public decimal EstimatedBudget { get; set; }

        [Required]
        public string Status { get; set; } = "Draft";

        public bool IsPolicyViolated { get; set; } = false;

        public string? PolicyViolationReason { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<TravelApproval> TravelApprovals { get; set; } = new List<TravelApproval>();

        public ICollection<Itinerary> Itineraries { get; set; } = new List<Itinerary>();

        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    }
}
