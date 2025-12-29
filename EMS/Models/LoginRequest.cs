namespace EMS.Models
{
    public class LoginRequest
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
        public int Role { get; set; }
    }
}
