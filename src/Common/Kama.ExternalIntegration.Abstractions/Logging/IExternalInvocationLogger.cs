namespace Kama.ExternalIntegration.Abstractions.Logging;

/// <summary>
/// Sink-agnostic contract for writing operational invocation log entries.
/// Implementations may dispatch to Serilog, MongoDB, SQL, OpenTelemetry, a composite sink, or any other backend.
/// This interface is intentionally write-only at this stage — querying, reporting, and business search
/// are out of scope and will be addressed in later tasks if needed.
/// </summary>
public interface IExternalInvocationLogger
{
    /// <summary>
    /// Record the beginning of an outbound invocation.
    /// Should be called once, before the outbound call is dispatched.
    /// </summary>
    /// <param name="entry">The log entry. <see cref="ExternalInvocationLogEntry.Status"/> is expected to be <see cref="ExternalInvocationStatus.Started"/>.</param>
    /// <param name="cancellationToken">Token to observe while writing.</param>
    Task LogStartedAsync(ExternalInvocationLogEntry entry, CancellationToken cancellationToken = default);

    /// <summary>
    /// Record the completion (success, failure, cancellation, or timeout) of an outbound invocation.
    /// Should be called once, after the outbound call has returned or terminated.
    /// </summary>
    /// <param name="entry">
    /// The completed log entry. <see cref="ExternalInvocationLogEntry.Status"/> is expected to be one of
    /// <see cref="ExternalInvocationStatus.Succeeded"/>, <see cref="ExternalInvocationStatus.Failed"/>,
    /// <see cref="ExternalInvocationStatus.Cancelled"/>, <see cref="ExternalInvocationStatus.Timeout"/>,
    /// or <see cref="ExternalInvocationStatus.Unknown"/>.
    /// </param>
    /// <param name="cancellationToken">Token to observe while writing.</param>
    Task LogCompletedAsync(ExternalInvocationLogEntry entry, CancellationToken cancellationToken = default);
}
