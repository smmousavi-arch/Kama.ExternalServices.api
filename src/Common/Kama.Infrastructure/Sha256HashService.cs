using Kama.Application;
using Kama.Domain.Security;

namespace Kama.Infrastructure;

public class Sha256HashService : IHashService
{
    public string GetHash(string plainText)
    {
        return HashSha256.Hash(plainText);
    }
}
