using Microsoft.EntityFrameworkCore;
using TMS.Buisness.DTOs;
using TMS.Buisness.Services.Interfaces;
using TMS.Data;
using TMS.Data.Entities;

namespace TMS.Buisness.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _appDbContext;

        public UserService(AppDbContext context)
        {
            _appDbContext = context;
        }

        //all
        public async Task<object> GetAllUsers()
        {
            try
            {
                var users = await _appDbContext.Users
                    .Include(u => u.Role)
                    .Include(u => u.Department)
                    .Select(u => new
                    {
                        u.UserId,
                        FullName = u.FirstName + " " + u.LastName,
                        u.Email,
                        RoleName = u.Role.RoleName,
                        DepartmentName = u.Department.DepartmentName,
                        u.IsActive
                    })
                    .ToListAsync();

                return users;
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        //get by if
        public async Task<object> GetUserById(int id)
        {
            try
            {
                var user = await _appDbContext.Users
                    .Include(u => u.Role)
                    .Include(u => u.Department)
                    .Where(u => u.UserId == id)
                    .Select(u => new
                    {
                        u.UserId,
                        u.FirstName,
                        u.LastName,
                        u.Email,
                        u.RoleId,
                        RoleName = u.Role.RoleName,
                        u.DepartmentId,
                        DepartmentName = u.Department.DepartmentName,
                        u.IsActive
                    })
                    .FirstOrDefaultAsync();

                if (user == null)
                    return "User not found";

                return user;
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        // create
        public async Task<object> CreateUser(UserDTO userDto)
        {
            try
            {
                var emailExists = await _appDbContext.Users
                    .AnyAsync(u => u.Email == userDto.Email);

                if (emailExists)
                    return "Email already exists";

                if (string.IsNullOrWhiteSpace(userDto.Password))
                    return "Password is required";

                var user = new User
                {
                    FirstName = userDto.FirstName,
                    LastName = userDto.LastName,
                    Email = userDto.Email,

                    Password = BCrypt.Net.BCrypt.HashPassword(userDto.Password),

                    RoleId = userDto.RoleId,
                    DepartmentId = userDto.DepartmentId,
                    IsActive = true
                };

                _appDbContext.Users.Add(user);
                await _appDbContext.SaveChangesAsync();

                return "User created successfully";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> UpdateUser(int id, UserDTO userDto)
        {
            try
            {
                var user = await _appDbContext.Users.FindAsync(id);

                if (user == null)
                    return "User not found";

                var emailExists = await _appDbContext.Users
                    .AnyAsync(u => u.Email == userDto.Email && u.UserId != id);

                if (emailExists)
                    return "Email already exists";

                user.FirstName = userDto.FirstName;
                user.LastName = userDto.LastName;
                user.Email = userDto.Email;
                user.RoleId = userDto.RoleId;
                user.DepartmentId = userDto.DepartmentId;

                if (!string.IsNullOrWhiteSpace(userDto.Password))
                {
                    user.Password = BCrypt.Net.BCrypt.HashPassword(userDto.Password);
                }

                await _appDbContext.SaveChangesAsync();

                return "User updated successfully";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> ChangeUserStatus(int id)
        {
            try
            {
                var user = await _appDbContext.Users.FindAsync(id);

                if (user == null)
                    return "User not found";

                user.IsActive = !user.IsActive;

                await _appDbContext.SaveChangesAsync();

                if (user.IsActive)
                    return "User activated successfully";

                return "User deactivated successfully";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> GetRoles()
        {
            try
            {
                var roles = await _appDbContext.Roles
                    .Select(r => new
                    {
                        r.RoleId,
                        r.RoleName
                    })
                    .ToListAsync();

                return roles;
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public async Task<object> GetDepartments()
        {
            try
            {
                var departments = await _appDbContext.Departments
                    .Select(d => new
                    {
                        d.DepartmentId,
                        d.DepartmentName,
                        d.ManagerId
                    })
                    .ToListAsync();

                return departments;
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }
    }
}