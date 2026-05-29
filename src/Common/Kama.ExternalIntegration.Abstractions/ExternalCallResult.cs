namespace Kama.ExternalIntegration.Abstractions;

/// <summary>
/// Standardized envelope for the outcome of a single outbound call to an external provider.
/// Carries the payload (when successful), a normalized error classification (when not),
/// and technical metadata (HTTP and provider status codes, latency, attempt count, invocation id).
/// Intentionally dependency-free — does not reference <c>Kama.Domain.Result</c>.
/// </summary>
/// <typeparam name="T">Type of the response payload.</typeparam>
public sealed record ExternalCallResult<T>
{
    /// <summary><c>true</c> if the call completed successfully.</summary>
    public bool IsSuccess { get; init; }

    /// <summary>Response payload. <c>null</c> when <see cref="IsSuccess"/> is <c>false</c>.</summary>
    public T? Data { get; init; }

    /// <summary>Normalized error classification. <see cref="ExternalErrorType.None"/> when successful.</summary>
    public ExternalErrorType ErrorType { get; init; }

    /// <summary>Stable internal error code chosen by the connector (suitable for log filtering and SDK error mapping).</summary>
    public string? ErrorCode { get; init; }

    /// <summary>Human-readable error message (already normalized; safe to log).</summary>
    public string? ErrorMessage { get; init; }

    /// <summary>Raw error code as returned by the provider, before normalization.</summary>
    public string? ProviderErrorCode { get; init; }

    /// <summary>Raw error message as returned by the provider, before normalization.</summary>
    public string? ProviderErrorMessage { get; init; }

    /// <summary>HTTP status code from the provider response, if the call reached HTTP.</summary>
    public int? HttpStatusCode { get; init; }

    /// <summary>Provider-specific status code (SOAP fault code, gateway status, business status), if any.</summary>
    public string? ProviderStatusCode { get; init; }

    /// <summary>Wall-clock duration of the call, including retries.</summary>
    public TimeSpan Duration { get; init; }

    /// <summary>Number of attempts made. Always greater than or equal to <c>1</c>.</summary>
    public int AttemptCount { get; init; } = 1;

    /// <summary>Identifier of this invocation in the operational invocation log.</summary>
    public string? InvocationId { get; init; }

    /// <summary><c>true</c> when <see cref="ErrorType"/> is <see cref="ExternalErrorType.Timeout"/>.</summary>
    public bool IsTimeout => ErrorType == ExternalErrorType.Timeout;

    /// <summary>
    /// <c>true</c> if the connector believes the failure is safe to retry under the configured policy
    /// (e.g. transient network error, provider unavailable, rate limited with retry-after).
    /// </summary>
    public bool IsRetryable { get; init; }

    /// <summary>Create a successful result.</summary>
    public static ExternalCallResult<T> Success(
        T data,
        TimeSpan duration,
        int attemptCount = 1,
        string? invocationId = null,
        int? httpStatusCode = null,
        string? providerStatusCode = null) => new()
    {
        IsSuccess = true,
        Data = data,
        ErrorType = ExternalErrorType.None,
        Duration = duration,
        AttemptCount = NormalizeAttemptCount(attemptCount),
        InvocationId = invocationId,
        HttpStatusCode = httpStatusCode,
        ProviderStatusCode = providerStatusCode,
        IsRetryable = false
    };

    /// <summary>Create a failed result.</summary>
#pragma warning disable S107 // Methods should not have too many parameters — the failure envelope is intentionally rich.
    public static ExternalCallResult<T> Failure(
        ExternalErrorType errorType,
        string errorCode,
        string errorMessage,
        TimeSpan duration,
        int attemptCount = 1,
        string? invocationId = null,
        int? httpStatusCode = null,
        string? providerStatusCode = null,
        string? providerErrorCode = null,
        string? providerErrorMessage = null,
        bool isRetryable = false)
#pragma warning restore S107
    {
        ArgumentException.ThrowIfNullOrEmpty(errorCode);
        ArgumentException.ThrowIfNullOrEmpty(errorMessage);

        return new ExternalCallResult<T>
        {
            IsSuccess = false,
            Data = default,
            ErrorType = errorType,
            ErrorCode = errorCode,
            ErrorMessage = errorMessage,
            ProviderErrorCode = providerErrorCode,
            ProviderErrorMessage = providerErrorMessage,
            HttpStatusCode = httpStatusCode,
            ProviderStatusCode = providerStatusCode,
            Duration = duration,
            AttemptCount = NormalizeAttemptCount(attemptCount),
            InvocationId = invocationId,
            IsRetryable = isRetryable
        };
    }

    private static int NormalizeAttemptCount(int attemptCount) =>
        attemptCount < 1 ? 1 : attemptCount;
}
