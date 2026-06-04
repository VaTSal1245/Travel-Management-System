using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TMS.Buisness.DTOs;
using TMS.Buisness.Services.Interfaces;
using TMS.Data;
using TMS.Data.Entities;

namespace TMS.Buisness.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _appDbContext;
        private readonly IConfiguration _configuration;

        public AuthService(AppDbContext context, IConfiguration configuration)
        {
            _appDbContext = context;
            _configuration = configuration;
        }

        public async Task<object?> Login(LoginDTO loginDto)
        {
            try
            {
                var user = await _appDbContext.Users
                    .Include(u => u.Role)
                    .Include(u => u.Department)
                    .FirstOrDefaultAsync(u =>
                        u.Email == loginDto.Email &&
                        u.IsActive == true);

                if (user == null)
                    return null;

                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.Password);

                if (!isPasswordValid)
                    return null;

                var token = GenerateToken(user);

                return new
                {
                    user.UserId,
                    FullName = user.FirstName + " " + user.LastName,
                    user.Email,
                    Role = user.Role.RoleName,
                    user.DepartmentId,
                    DepartmentName = user.Department.DepartmentName,
                    Token = token
                };
            }
            catch(Exception ex)
            {
                return ex.Message;
            }
        }

        private string GenerateToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.RoleName),
                new Claim("DepartmentId", user.DepartmentId.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)
            );

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(
                    Convert.ToDouble(_configuration["Jwt:ExpireMinutes"])
                ),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<object> Register(UserDTO userDto)
        {
            try
            {
                var emailExists = await _appDbContext.Users
                    .AnyAsync(u => u.Email == userDto.Email);

                if (emailExists)
                    return "Email already exists";

                if (string.IsNullOrWhiteSpace(userDto.Password))
                    return "Password is required";

                var roleExists = await _appDbContext.Roles
                    .AnyAsync(r => r.RoleId == userDto.RoleId);

                if (!roleExists)
                    return "Invalid role";

                var departmentExists = await _appDbContext.Departments
                    .AnyAsync(d => d.DepartmentId == userDto.DepartmentId);

                if (!departmentExists)
                    return "Invalid department";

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

                return "User registered successfully";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }
    }
}