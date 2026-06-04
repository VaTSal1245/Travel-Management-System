using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMS.Data.Entities
{
    public class TravelPolicy
    {
        [Key]
        public int TravelPolicyId { get; set; }

        public int DepartmentId { get; set; }

        public Department? Department { get; set; }

        public decimal MaxBudget { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
