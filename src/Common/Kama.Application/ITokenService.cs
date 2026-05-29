using System.Security.Claims;

namespace Kama.Application;

public interface ITokenService
{
    Task<GenerateToken> GenerateAccessTokenAsync(List<Claim> claims,
        double? expiryMinutes = null,
        CancellationToken cancellationToken = default);

    GenerateToken GenerateRefreshToken();

    Task<ClaimsPrincipal> ValidateTokenAsync(string token, CancellationToken cancellationToken = default);

    List<Claim> SetDefaultClaims(Guid userId);
}


public sealed class GenerateToken(string token, int expireTimeInSecond)
{
    public string Token => token;
    public int ExpireTimeInSecond => expireTimeInSecond;
}
