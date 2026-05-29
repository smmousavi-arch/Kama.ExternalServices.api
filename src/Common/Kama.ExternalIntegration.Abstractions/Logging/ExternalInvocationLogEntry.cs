using System.Collections.ObjectModel;

namespace Kama.ExternalIntegration.Abstractions.Logging;

/// <summary>
/// One operational invocation log record describing a single outbound call to an external provider.
/// Records identity, lifecycle status, technical metadata, and (optionally) masked snapshots.
/// Intended for audit, troubleshooting, observability, and provider-call reporting only —
/// <b>not</b> as a business datastore.
/// </summary>
/// <remarks>
/// This record is intentionally storage-agnostic. It carries no EF Core attributes, no MongoDB attributes,
/// no table names, and no database-specific identifiers. Persistence is the responsibility of the
/// concrete <see cref="IExternalInvocationLogger"/> implementation.
/// </remarks>
/// <param name="InvocationId">Stable identifier of this invocation. Produced by <see cref="IExternalInvocationIdGenerator"/>.</param>
/// <param name="ServiceName">Logical service the call belongs to (e.g. <c>CivilRegistry</c>).</param>
/// <param name="OperationName">Operation being invoked (e.g. <c>GetPersonIdentity</c>).</param>
/// <param name="ProviderName">Concrete provider implementation used (e.g. <c>Gsb</c>, <c>ApiManagement</c>).</param>
/// <param name="CallKind">Classification of the call. See <see cref="ExternalCallKind"/>.</param>
/// <param name="Status">Lifecycle/outcome status. See <see cref="ExternalInvocationStatus"/>.</param>
/// <param name="CorrelationId">Caller-supplied correlation id propagated end-to-end.</param>
/// <param name="StartedAt">Timestamp when the invocation was initiated (UTC).</param>
#pragma warning disable S107 // Methods should not have too many parameters — the log entry intentionally captures the full invocation identity.
public sealed record ExternalInvocationLogEntry(
    string InvocationId,
    string ServiceName,
    string OperationName,
    string ProviderName,
    ExternalCallKind CallKind,
    ExternalInvocationStatus Status,
    string CorrelationId,
    DateTimeOffset StartedAt)
#pragma warning restore S107
{
    private static readonly IReadOnlyDictionary<string, string> EmptyTags =
        new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(0));

    /// <summary>Distributed trace id (e.g. W3C traceparent / OTel TraceId), if available.</summary>
    public string? TraceId { get; init; }

    /// <summary>Idempotency key for command-like invocations.</summary>
    public string? IdempotencyKey { get; init; }

    /// <summary>Internal module that initiated the call.</summary>
    public string? CallerModule { get; init; }

    /// <summary>End-user id of the caller, if known. Subject to masking when persisted.</summary>
    public string? CallerUserId { get; init; }

    /// <summary>Timestamp when the invocation completed (UTC). <c>null</c> while still in flight.</summary>
    public DateTimeOffset? FinishedAt { get; init; }

    /// <summary>Wall-clock duration of the invocation. <c>null</c> while still in flight.</summary>
    public TimeSpan? Duration { get; init; }

    private readonly int _attemptCount = 1;

    /// <summary>Number of attempts made. Always greater than or equal to <c>1</c>.</summary>
    public int AttemptCount
    {
        get => _attemptCount;
        init => _attemptCount = value < 1 ? 1 : value;
    }

    /// <summary>HTTP status code from the provider response, if the call reached HTTP.</summary>
    public int? HttpStatusCode { get; init; }

    /// <summary>Provider-specific status code (SOAP fault code, gateway status, business status), if any.</summary>
    public string? ProviderStatusCode { get; init; }

    /// <summary>Normalized error classification. <see cref="ExternalErrorType.None"/> when successful.</summary>
    public ExternalErrorType ErrorType { get; init; }

    /// <summary>Stable internal error code chosen by the connector.</summary>
    public string? ErrorCode { get; init; }

    /// <summary>Human-readable, normalized error message.</summary>
    public string? ErrorMessage { get; init; }

    /// <summary>Raw error code as returned by the provider, before normalization.</summary>
    public string? ProviderErrorCode { get; init; }

    /// <summary>Raw error message as returned by the provider, before normalization.</summary>
    public string? ProviderErrorMessage { get; init; }

    /// <summary>Masked snapshot of the request payload, when capture was enabled.</summary>
    public ExternalInvocationSnapshot? RequestSnapshot { get; init; }

    /// <summary>Masked snapshot of the response payload, when capture was enabled.</summary>
    public ExternalInvocationSnapshot? ResponseSnapshot { get; init; }

    /// <summary>Deterministic hash of the normalized request payload (independent of snapshot capture).</summary>
    public string? RequestHash { get; init; }

    /// <summary>
    /// Free-form tags attached to the log entry (propagated to logs, traces, and metrics).
    /// Never <c>null</c>; defaults to an empty read-only dictionary.
    /// </summary>
    public IReadOnlyDictionary<string, string> Tags { get; init; } = EmptyTags;
}
