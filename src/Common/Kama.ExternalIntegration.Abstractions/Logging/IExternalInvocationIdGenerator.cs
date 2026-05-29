namespace Kama.ExternalIntegration.Abstractions.Logging;

/// <summary>
/// Produces stable identifiers for operational invocation log entries.
/// Decouples ExternalIntegration Core from any specific id strategy
/// (GUID, ULID, KSUID, snowflake, deterministic hash, etc.).
/// </summary>
public interface IExternalInvocationIdGenerator
{
    /// <summary>
    /// Create a new identifier for an outbound invocation.
    /// The returned value must be non-empty and stable for the lifetime of the log entry.
    /// </summary>
    string CreateId();
}
