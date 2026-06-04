using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMS.Data.Entities
{
    public class TravelApproval
    {
        [Key]
        public int TravelApprovalId { get; set; }

        public int TravelRequestId { get; set; }

        public TravelRequest TravelRequest { get; set; } = null!;

        public int ApproverId { get; set; }

        public User Approver { get; set; } = null!;

        [Required]
        public string Action { get; set; } = string.Empty;

        public string? Comment { get; set; }

        public DateTime ActionDate { get; set; } = DateTime.Now;
    }
}
