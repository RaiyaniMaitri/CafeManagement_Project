namespace API_CM.Models
{
    public class UserLoginModel
    {
        public string? FullName { get; set; }

        public string? Email { get; set; }

        public string? PasswordHash { get; set; }

        public string? UserType { get; set; }

    }
}
