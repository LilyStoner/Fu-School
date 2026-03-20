namespace Fu_School.Models.DTOs
{
    public class LoginResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public UserDto? User { get; set; }
        public string? Token { get; set; }
        public DateTime? ExpiresAtUtc { get; set; }
    }

    public class UserDto
    {
        public int UserId { get; set; }
        public string Phone { get; set; } = null!;
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? AvatarUrl { get; set; }
        public List<string> Roles { get; set; } = new();
    }
}