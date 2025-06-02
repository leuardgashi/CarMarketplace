using CarMarketplace.Models;

namespace CarMarketplace.Services.Jwt
{
    public interface ITokenService
    {
        string GenerateToken(User user, string roleName);
    }
}
