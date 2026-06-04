using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.Buisness.DTOs;

namespace TMS.Buisness.Services.Interfaces
{
    public interface IUserService
    {
        Task<object> GetAllUsers();

        Task<object> GetUserById(int id);

        Task<object> CreateUser(UserDTO userDTO);

        Task<object> UpdateUser(int id, UserDTO userDTO);

        Task<object> ChangeUserStatus(int id);

        Task<object> GetRoles();

        Task<object> GetDepartments();
    }
}
