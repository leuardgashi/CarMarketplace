using CarMarketplace.Models;

namespace CarMarketplace.Dto
{
    public class UserDto
    {
        public int Id { get; set; }

        public string? FullName { get; set; }

        public string Email { get; set; } = null!;

        public string? PasswordHash { get; set; }

        public string? PhoneNumber { get; set; }

        public string? UserImage { get; set; }

        public int? RoleId { get; set; }

        public int? AddressId { get; set; }

        public bool? IsVerified { get; set; }

        public bool? IsActive { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

    }

    public class UserResponse
    {
        public int Id { get; set; }

        public string? FullName { get; set; }

        public string Email { get; set; } = null!;

        public string? PhoneNumber { get; set; }

        public int? RoleId { get; set; }

        public bool? IsActive { get; set; }

    }

    public class UserRequest
    {
        public int Id { get; set; }

        public string? FullName { get; set; }

        public string Email { get; set; } = null!;

        public string? Password { get; set; }

        public string? PhoneNumber { get; set; }

        public int? RoleId { get; set; }

        public bool? IsActive { get; set; }
    }
}
