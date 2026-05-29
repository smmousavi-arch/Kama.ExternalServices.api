namespace Kama.ExternalIntegration.Abstractions.Logging;

/// <summary>
/// Lifecycle/outcome status of an outbound external service invocation.
/// Recorded on every operational invocation log entry.
/// </summary>
public enum ExternalInvocationStatus
{
    /// <summary>The invocation has been initiated but has not yet completed.</summary>
    Started = 0,

    /// <summary>The invocation completed successfully.</summary>
    Succeeded = 1,

    /// <summary>The invocation completed with a normalized failure (see <see cref="ExternalErrorType"/>).</summary>
    Failed = 2,

    /// <summary>The invocation was cancelled by the caller before completion.</summary>
    Cancelled = 3,

    /// <summary>The invocation did not complete within the configured timeout.</summary>
    Timeout = 4,

    /// <summary>The outcome could not be classified.</summary>
    Unknown = 99
}
