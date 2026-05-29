using System.Security.Cryptography;

namespace Kama.Domain.Security;

public sealed class OneTimePasswordGenerator
{
    public static string Generate(int length)
    {
        const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string lower = "abcdefghijklmnopqrstuvwxyz";
        const string digits = "0123456789";
        const string special = "@#$";
        const string allChars = upper + lower + digits + special;

        char[] otp = new char[length];
        byte[] randomBytes = new byte[length];

        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomBytes);
        }

        otp[0] = upper[randomBytes[0] % upper.Length];
        otp[1] = lower[randomBytes[1] % lower.Length];
        otp[2] = digits[randomBytes[2] % digits.Length];
        otp[3] = special[randomBytes[3] % special.Length];

        for (int i = 4; i < length; i++)
        {
            otp[i] = allChars[randomBytes[i] % allChars.Length];
        }

        return new string(otp.OrderBy(_ => randomBytes[_ % length]).ToArray());
    }
}
