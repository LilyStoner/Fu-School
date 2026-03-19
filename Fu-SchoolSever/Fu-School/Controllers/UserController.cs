using Fu_School.Models;
using Fu_School.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fu_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly FuSchoolContext _context;

        public UserController(FuSchoolContext context)
        {
            _context = context;
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<UserDto>> GetUser(int userId)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                    .FirstOrDefaultAsync(u => u.UserId == userId);

                if (user == null) return NotFound("User not found");

                return Ok(new UserDto
                {
                    UserId = user.UserId,
                    Phone = user.Phone,
                    FullName = user.FullName,
                    Email = user.Email,
                    AvatarUrl = user.AvatarUrl,
                    Roles = user.UserRoles.Select(ur => ur.Role.RoleName).ToList()
                });
            }
            catch (Exception)
            {
                return StatusCode(500, "Error getting user info");
            }
        }

        [HttpPut("{userId}")]
        public async Task<ActionResult> UpdateUser(int userId, [FromBody] UpdateUserRequest request)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null) return NotFound("User not found");

                if (!string.IsNullOrEmpty(request.FullName))
                    user.FullName = request.FullName;

                if (!string.IsNullOrEmpty(request.Email))
                    user.Email = request.Email;

                await _context.SaveChangesAsync();
                return Ok(new { Message = "Updated successfully" });
            }
            catch (Exception)
            {
                return StatusCode(500, "Error updating user");
            }
        }

        [HttpPost("{userId}/change-password")]
        public async Task<ActionResult> ChangePassword(int userId, [FromBody] ChangePasswordRequest request)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null) return NotFound("User not found");

                if (user.PasswordHash != request.OldPassword)
                    return BadRequest("Old password incorrect");

                user.PasswordHash = request.NewPassword;
                await _context.SaveChangesAsync();
                return Ok(new { Message = "Password changed successfully" });
            }
            catch (Exception)
            {
                return StatusCode(500, "Error changing password");
            }
        }
    }

    public class UpdateUserRequest
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
    }

    public class ChangePasswordRequest
    {
        public string OldPassword { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
    }
}