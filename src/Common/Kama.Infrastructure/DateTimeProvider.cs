
using Kama.Domain;

namespace Kama.Infrastructure;
public class DateTimeProvider : IDateTimeProvider
{
    public DateTime Now => DateTime.Now;

    public DateTime UTC => DateTime.UtcNow;
}
