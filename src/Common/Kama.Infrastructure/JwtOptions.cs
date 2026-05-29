namespace Kama.Infrastructure;

public class JwtOptions
{
    public static string SectionName => "Jwt";

    public string Issuer { get; set; }
    public string Audience { get; set; }
    public string PrivateKeyPath { get; set; }
    public string PublicKeyPath { get; set; }
    public int ExpiryMinutes { get; set; }
    public int ExpiryMinutesRefreshToken { get; set; }
}
