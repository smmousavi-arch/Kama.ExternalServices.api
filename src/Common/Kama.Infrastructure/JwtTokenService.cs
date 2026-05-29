using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Kama.Application;
using Kama.Domain;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Kama.Infrastructure;

public sealed class JwtTokenService(
    IOptionsMonitor<JwtOptions> jwtOptions,
    IDateTimeProvider dateTimeProvider) : ITokenService
{
    public async Task<GenerateToken> GenerateAccessTokenAsync
        (List<Claim> claims,
        double? expiryMinutes = null,
        CancellationToken cancellationToken = default)
    {
        var privateKey = RSA.Create();
        string file = await File.ReadAllTextAsync(jwtOptions.CurrentValue.PrivateKeyPath, cancellationToken);
        privateKey.ImportFromPem(file);
        var credentials = new SigningCredentials(new RsaSecurityKey(privateKey), SecurityAlgorithms.RsaSha256);

        double expireTime = expiryMinutes ?? jwtOptions.CurrentValue.ExpiryMinutes;
        var token = new JwtSecurityToken(
            issuer: jwtOptions.CurrentValue.Issuer,
            audience: jwtOptions.CurrentValue.Audience,
            claims: claims,
            expires: dateTimeProvider.Now.AddMinutes(expireTime),
            signingCredentials: credentials
        );

        string jwtToken = new JwtSecurityTokenHandler().WriteToken(token);
        return new GenerateToken(token: jwtToken, expireTimeInSecond: (int)expireTime * 60);
    }

    public GenerateToken GenerateRefreshToken()
    {
        string refreshToken = Guid.NewGuid().ToString();
        return new GenerateToken(token: refreshToken, expireTimeInSecond: jwtOptions.CurrentValue.ExpiryMinutesRefreshToken * 60);
    }

    public List<Claim> SetDefaultClaims(Guid userId)
    {
        return
        [
             new(JwtRegisteredClaimNames.Sub, userId.ToString()),
             new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        ];
    }
    public async Task<ClaimsPrincipal> ValidateTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var publicKey = RSA.Create();
        string file = await File.ReadAllTextAsync(jwtOptions.CurrentValue.PublicKeyPath, cancellationToken);
        publicKey.ImportFromPem(file);

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtOptions.CurrentValue.Issuer,
            ValidAudience = jwtOptions.CurrentValue.Audience,
            IssuerSigningKey = new RsaSecurityKey(publicKey)
        };

        try
        {
            return tokenHandler.ValidateToken(token, validationParameters, out _);
        }
        catch
        {
            return null;
        }
    }

}
