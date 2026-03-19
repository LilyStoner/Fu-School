namespace Fu_School.Models.DTOs
{
    public class LoginRequest
    {
        public string Phone { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}