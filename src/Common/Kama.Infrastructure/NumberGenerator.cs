using Kama.Domain;

namespace Kama.Infrastructure;

public sealed class NumberGenerator : INumberGenerator
{
    public int Generate(int min = 0, int max = int.MaxValue) => Random.Shared.Next(min, max);
}
