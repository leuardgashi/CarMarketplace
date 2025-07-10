namespace CarMarketplace.Dto
{
    public class LoginDto
    {
        public string Email { get; set; } = null!;

        public string Password { get; set; } = null!;
    }

    public class RegisterDto
    {
        public string? FullName { get; set; }

        public string Email { get; set; } = null!;

        public string? Password { get; set; }

        public string? PhoneNumber { get; set; }
    }
}
