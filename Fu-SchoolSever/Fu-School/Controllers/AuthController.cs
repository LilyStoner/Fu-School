using Fu_School.Models;
using Fu_School.Models.DTOs;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Fu_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly FuSchoolContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _configuration;

        public AuthController(FuSchoolContext context, IPasswordHasher<User> passwordHasher, IConfiguration configuration)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }

        private (string Token, DateTime ExpiresAtUtc) GenerateJwtToken(User user, List<string> roles)
        {
            var key = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("Missing Jwt:Key in configuration.");
            var issuer = _configuration["Jwt:Issuer"] ?? "FuSchoolApi";
            var audience = _configuration["Jwt:Audience"] ?? "FuSchoolMobileApp";
            var expiryMinutes = int.TryParse(_configuration["Jwt:ExpiryMinutes"], out var parsedMinutes)
                ? parsedMinutes
                : 120;

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new(ClaimTypes.MobilePhone, user.Phone),
                new(ClaimTypes.Name, user.FullName ?? user.Phone)
            };

            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddMinutes(expiryMinutes);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expires,
                signingCredentials: credentials
            );

            var token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
            return (token, expires);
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

                var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
                if (verifyResult == PasswordVerificationResult.Failed)
                {
                    return Ok(new LoginResponse
                    {
                        Success = false,
                        Message = "Mat khau khong chinh xac"
                    });
                }

                var roles = user.UserRoles.Select(ur => ur.Role.RoleName).ToList();
                var jwt = GenerateJwtToken(user, roles);

                return Ok(new LoginResponse
                {
                    Success = true,
                    Message = "Dang nhap thanh cong",
                    Token = jwt.Token,
                    ExpiresAtUtc = jwt.ExpiresAtUtc,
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