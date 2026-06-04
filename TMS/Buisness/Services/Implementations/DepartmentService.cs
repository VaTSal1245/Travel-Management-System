using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.Buisness.Services.Interfaces;
using TMS.Data;
using TMS.Data.Entities;

namespace TMS.Buisness.Services.Implementations
{
    public class DepartmentService : IDepartmentService
    {
        private readonly AppDbContext _appdbcontext;

        public DepartmentService(AppDbContext appdbcontext)
        {
            _appdbcontext = appdbcontext;
        }

        public async Task<object> GetDepartments()
        {
            try
            {
                var departments = await _appdbcontext.Departments
                    .Include(d => d.Manager)
                    .Select(d => new
                    {
                        d.DepartmentId,
                        d.DepartmentName,
                        d.ManagerId,
                        ManagerName = d.Manager != null  ? d.Manager.FirstName + " " + d.Manager.LastName : "Not Assigned"
                    })
                    .ToListAsync();

                return departments;
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> AddDepartment(Department department)
        {
            try
            {
                var exists = await _appdbcontext.Departments
                    .AnyAsync(d => d.DepartmentName == department.DepartmentName);

                if (exists)
                    return "Department already exists";

                var newDepartment = new Department
                {
                    DepartmentName = department.DepartmentName,
                    ManagerId = department.ManagerId
                };

                _appdbcontext.Departments.Add(newDepartment);
                await _appdbcontext.SaveChangesAsync();

                return "Department added successfully";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> UpdateDepartment(int departmentId, Department department)
        {
            try
            {
                var existingDepartment = await _appdbcontext.Departments
                    .FirstOrDefaultAsync(d => d.DepartmentId == departmentId);

                if (existingDepartment == null)
                    return "Department not found";

                existingDepartment.DepartmentName = department.DepartmentName;

                await _appdbcontext.SaveChangesAsync();

                return "Department updated successfully";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> AssignManager(int departmentId, int managerId)
        {
            try
            {
                var department = await _appdbcontext.Departments
                    .FirstOrDefaultAsync(d => d.DepartmentId == departmentId);

                if (department == null)
                    return "Department not found";

                var manager = await _appdbcontext.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.UserId == managerId);

                if (manager == null)
                    return "Manager not found";

                if (manager.Role.RoleName != "Manager")
                    return "Selected user is not a manager";

                department.ManagerId = managerId;

                await _appdbcontext.SaveChangesAsync();

                return "Manager assigned successfully";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> GetPolicies()
        {
            try
            {
                var policies = await _appdbcontext.TravelPolicies
                    .Include(p => p.Department)
                    .Select(p => new
                    {
                        p.TravelPolicyId,
                        p.DepartmentId,
                        p.Department.DepartmentName,
                        p.MaxBudget,
                        p.IsActive
                    })
                    .ToListAsync();

                return policies;
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> SavePolicy(TravelPolicy policy)
        {
            try
            {
                var department = await _appdbcontext.Departments
                    .FirstOrDefaultAsync(d => d.DepartmentId == policy.DepartmentId);

                if (department == null)
                    return "Department not found";

                var existingPolicy = await _appdbcontext.TravelPolicies
                    .FirstOrDefaultAsync(p => p.DepartmentId == policy.DepartmentId);

                if (existingPolicy == null)
                {
                    var newPolicy = new TravelPolicy
                    {
                        DepartmentId = policy.DepartmentId,
                        MaxBudget = policy.MaxBudget,
                        IsActive = true
                    };

                    _appdbcontext.TravelPolicies.Add(newPolicy);
                }
                else
                {
                    existingPolicy.MaxBudget = policy.MaxBudget;
                    existingPolicy.IsActive = policy.IsActive;
                }

                await _appdbcontext.SaveChangesAsync();

                return "Policy saved successfully";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }
    }
}
