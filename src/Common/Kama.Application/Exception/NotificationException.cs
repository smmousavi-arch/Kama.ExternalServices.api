using Kama.Domain;

namespace Kama.Application.Exception;

public sealed class NotificationException : System.Exception
{
    public NotificationException(string requestName, Error? error = default, System.Exception? innerException = default)
        : base("Application exception", innerException)
    {
        RequestName = requestName;
        Error = error;
    }

    public string RequestName { get; }

    public Error? Error { get; }
}
