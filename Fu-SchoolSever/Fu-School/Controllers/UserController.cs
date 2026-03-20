using Fu_School.Models;
using Fu_School.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fu_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly FuSchoolContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserController(FuSchoolContext context, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        // GET: api/user?role=Student&keyword=an
        [HttpGet]
        public async Task<ActionResult<List<UserDto>>> GetUsers([FromQuery] string? role, [FromQuery] string? keyword)
        {
            try
            {
                var query = _context.Users
                    .Include(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(role))
                {
                    var normalizedRole = role.Trim().ToLower();
                    query = query.Where(u => u.UserRoles.Any(ur => ur.Role.RoleName.ToLower() == normalizedRole));
                }

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    var normalizedKeyword = keyword.Trim().ToLower();
                    query = query.Where(u =>
                        (u.FullName != null && u.FullName.ToLower().Contains(normalizedKeyword)) ||
                        u.Phone.ToLower().Contains(normalizedKeyword) ||
                        (u.Email != null && u.Email.ToLower().Contains(normalizedKeyword))
                    );
                }

                var users = await query
                    .OrderBy(u => u.FullName)
                    .ThenBy(u => u.UserId)
                    .Select(u => new UserDto
                    {
                        UserId = u.UserId,
                        Phone = u.Phone,
                        FullName = u.FullName,
                        Email = u.Email,
                        AvatarUrl = u.AvatarUrl,
                        Roles = u.UserRoles.Select(ur => ur.Role.RoleName).ToList()
                    })
                    .ToListAsync();

                return Ok(users);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error getting users");
            }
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

                var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.OldPassword);
                if (verifyResult == PasswordVerificationResult.Failed)
                    return BadRequest("Old password incorrect");

                user.PasswordHash = _passwordHasher.HashPassword(user, request.NewPassword);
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