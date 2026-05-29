using System.Security.Cryptography;
using System.Text;

namespace Kama.Domain.Security;

public sealed class HashSha256
{
    public static string Hash(string input)
    {
        byte[] byteValue = Encoding.UTF8.GetBytes(input);

        byte[] byteHash = SHA256.HashData(byteValue);

        return Convert.ToBase64String(byteHash);
    }
}
