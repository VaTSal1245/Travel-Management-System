using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.Buisness.DTOs;

namespace TMS.Buisness.Services.Interfaces
{
    public interface IAuthService
    {
        Task<object?> Login(LoginDTO loginDTO);
        Task<object> Register(UserDTO userDto);
    }
}
