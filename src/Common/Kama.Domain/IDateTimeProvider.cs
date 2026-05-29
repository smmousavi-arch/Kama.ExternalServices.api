
namespace Kama.Domain;
public interface IDateTimeProvider
{
    DateTime Now { get; }


    DateTime UTC { get; }
}
