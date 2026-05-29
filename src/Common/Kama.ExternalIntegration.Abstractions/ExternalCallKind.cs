namespace Kama.ExternalIntegration.Abstractions;

/// <summary>
/// Classifies the intent of an outbound call to an external provider.
/// Used by the ExternalIntegration Core to drive logging detail,
/// retry decisions, idempotency expectations, and observability tags.
/// </summary>
public enum ExternalCallKind
{
    /// <summary>
    /// Read / inquiry operation with no provider-side side effect
    /// (e.g. CivilRegistry person lookup, Shahkar mobile match, PostalCode lookup, Central Bank Sheba inquiry).
    /// </summary>
    Query = 0,

    /// <summary>
    /// Operation with an external side effect (e.g. SendSms).
    /// Typically requires an idempotency key.
    /// </summary>
    Command = 1,

    /// <summary>
    /// Fire-and-forget or provider notification operation.
    /// Reserved for future use.
    /// </summary>
    Notification = 2,

    /// <summary>
    /// Controlled direct call used for diagnostics, smoke tests,
    /// health checks, or debugging. Not expected to be part of normal business flow.
    /// </summary>
    Diagnostic = 3
}
