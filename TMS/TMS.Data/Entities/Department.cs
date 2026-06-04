using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMS.Data.Entities
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        public string DepartmentName { get; set; } = string.Empty;

        public int? ManagerId { get; set; }

        public User? Manager { get; set; }

        public ICollection<User> Users { get; set; } = new List<User>();

        public ICollection<TravelRequest> TravelRequests { get; set; } = new List<TravelRequest>();

        public ICollection<TravelPolicy> TravelPolicies { get; set; } = new List<TravelPolicy>();
    }
}
