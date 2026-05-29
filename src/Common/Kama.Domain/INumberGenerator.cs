namespace Kama.Domain;

public interface INumberGenerator
{
    int Generate(int min = 0, int max = int.MaxValue);
}

