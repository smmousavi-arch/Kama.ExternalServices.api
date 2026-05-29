using System.Collections.ObjectModel;

namespace Kama.ExternalIntegration.Abstractions;

/// <summary>
/// Per-call ambient context for an outbound call to an external provider.
/// Carries identity (service / operation / provider), correlation, tracing,
/// snapshot policy, and free-form tags. Intentionally has no dependency on
/// ASP.NET <c>HttpContext</c>, <see cref="System.Diagnostics.Activity"/>,
/// or any connector module.
/// </summary>
/// <param name="ServiceName">Logical service the call belongs to (e.g. <c>CivilRegistry</c>, <c>Shahkar</c>).</param>
/// <param name="OperationName">Operation being invoked (e.g. <c>GetPersonIdentity</c>, <c>SendSms</c>).</param>
/// <param name="ProviderName">Concrete provider implementation chosen (e.g. <c>Gsb</c>, <c>ApiManagement</c>, <c>Magfa</c>).</param>
/// <param name="CallKind">Classification of the call. See <see cref="ExternalCallKind"/>.</param>
/// <param name="CorrelationId">Caller-supplied correlation id propagated end-to-end across services.</param>
public sealed record ExternalCallContext(
    string ServiceName,
    string OperationName,
    string ProviderName,
    ExternalCallKind CallKind,
    string CorrelationId)
{
    private static readonly IReadOnlyDictionary<string, string> EmptyTags =
        new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(0));

    /// <summary>Distributed trace id (e.g. W3C traceparent / OTel TraceId), if available.</summary>
    public string? TraceId { get; init; }

    /// <summary>Idempotency key for command-like calls. Required for safe retries of side-effectful operations.</summary>
    public string? IdempotencyKey { get; init; }

    /// <summary>Internal module that initiated the call (for diagnostics and per-caller telemetry).</summary>
    public string? CallerModule { get; init; }

    /// <summary>End-user id of the caller, if known. Subject to masking when logged.</summary>
    public string? CallerUserId { get; init; }

    /// <summary>If <c>true</c>, the invocation log should persist a masked snapshot of the request payload.</summary>
    public bool CaptureRequestSnapshot { get; init; }

    /// <summary>If <c>true</c>, the invocation log should persist a masked snapshot of the response payload.</summary>
    public bool CaptureResponseSnapshot { get; init; }

    /// <summary>
    /// Free-form tags attached to the call (propagated to logs, traces, and metrics).
    /// Never <c>null</c>; defaults to an empty read-only dictionary.
    /// </summary>
    public IReadOnlyDictionary<string, string> Tags { get; init; } = EmptyTags;
}
