using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.Data.Entities;

namespace TMS.Buisness.Services.Interfaces
{
    public interface IDepartmentService
    {
        Task<object> GetDepartments();

        Task<object> AddDepartment(Department department);

        Task<object> UpdateDepartment(int departmentId, Department department);

        Task<object> AssignManager(int departmentId, int managerId);

        Task<object> GetPolicies();

        Task<object> SavePolicy(TravelPolicy policy);
    }
}
