namespace Kama.ExternalIntegration.Abstractions;

/// <summary>
/// Canonical tag/key names used when enriching logs, traces, and metrics
/// for outbound external calls. Connectors and the ExternalIntegration Core
/// must use these constants so observability stays consistent across providers.
/// </summary>
public static class ExternalCallTagNames
{
    /// <summary>Logical service name (e.g. <c>CivilRegistry</c>).</summary>
    public const string ServiceName = "external.service.name";

    /// <summary>Operation being invoked (e.g. <c>GetPersonIdentity</c>).</summary>
    public const string OperationName = "external.operation.name";

    /// <summary>Concrete provider implementation (e.g. <c>Gsb</c>, <c>ApiManagement</c>).</summary>
    public const string ProviderName = "external.provider.name";

    /// <summary>Classification of the call. See <see cref="ExternalCallKind"/>.</summary>
    public const string CallKind = "external.call.kind";

    /// <summary>End-to-end correlation id propagated by callers.</summary>
    public const string CorrelationId = "correlation.id";

    /// <summary>Distributed trace id (W3C / OTel).</summary>
    public const string TraceId = "trace.id";

    /// <summary>Idempotency key for command-like calls.</summary>
    public const string IdempotencyKey = "idempotency.key";

    /// <summary>Identifier of the operational invocation log record.</summary>
    public const string InvocationId = "external.invocation.id";

    /// <summary>Total number of attempts made for the call.</summary>
    public const string AttemptCount = "external.attempt.count";

    /// <summary>Wall-clock duration in milliseconds.</summary>
    public const string DurationMs = "external.duration.ms";

    /// <summary><c>true</c> / <c>false</c> outcome of the call.</summary>
    public const string Success = "external.success";

    /// <summary>Normalized error category. See <see cref="ExternalErrorType"/>.</summary>
    public const string ErrorType = "external.error.type";

    /// <summary>Connector-chosen stable error code.</summary>
    public const string ErrorCode = "external.error.code";

    /// <summary>HTTP status code returned by the provider.</summary>
    public const string HttpStatusCode = "http.status_code";

    /// <summary>Provider-specific status code (SOAP fault, gateway status, business status).</summary>
    public const string ProviderStatusCode = "external.provider.status_code";
}
