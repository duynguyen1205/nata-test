using System.Security.Claims;

namespace StoreManagement.SERVICE.Abstractions.IJwtServices;

public interface IJwtServices
{
    public string GenerateAccessToken(IEnumerable<Claim> claims);
    
    public string GenerateRefreshToken();
}