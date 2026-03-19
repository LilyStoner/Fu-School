using Fu_School.Models;
using Fu_School.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fu_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly FuSchoolContext _context;

        public AuthController(FuSchoolContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Phone) || string.IsNullOrEmpty(request.Password))
                {
                    return Ok(new LoginResponse
                    {
                        Success = false,
                        Message = "So dien thoai va mat khau khong duoc de trong"
                    });
                }

                var user = await _context.Users
                    .Include(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                    .FirstOrDefaultAsync(u => u.Phone == request.Phone);

                if (user == null)
                {
                    return Ok(new LoginResponse
                    {
                        Success = false,
                        Message = "So dien thoai khong ton tai"
                    });
                }

                if (user.PasswordHash != request.Password)
                {
                    return Ok(new LoginResponse
                    {
                        Success = false,
                        Message = "Mat khau khong chinh xac"
                    });
                }

                var roles = user.UserRoles.Select(ur => ur.Role.RoleName).ToList();

                return Ok(new LoginResponse
                {
                    Success = true,
                    Message = "Dang nhap thanh cong",
                    User = new UserDto
                    {
                        UserId = user.UserId,
                        Phone = user.Phone,
                        FullName = user.FullName,
                        Email = user.Email,
                        AvatarUrl = user.AvatarUrl,
                        Roles = roles
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new LoginResponse
                {
                    Success = false,
                    Message = $"Co loi xay ra: {ex.Message}"
                });
            }
        }
    }
}