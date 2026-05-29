namespace Kama.ExternalIntegration.Abstractions;

/// <summary>
/// Normalized vocabulary of error categories returned by external providers.
/// Connectors must map provider-specific technical and business errors onto these values
/// so that logs, metrics, retry decisions, and SDK error mapping stay consistent across providers.
/// </summary>
public enum ExternalErrorType
{
    /// <summary>No error. Used on successful results.</summary>
    None = 0,

    /// <summary>The provider did not respond within the configured timeout.</summary>
    Timeout = 1,

    /// <summary>Network-level failure (DNS, connection refused, TLS handshake, socket reset, etc.).</summary>
    NetworkError = 2,

    /// <summary>Authentication with the provider failed (invalid credentials, expired token, missing key).</summary>
    AuthenticationFailed = 3,

    /// <summary>Authentication succeeded but the caller is not authorized to perform the operation.</summary>
    AuthorizationFailed = 4,

    /// <summary>The provider rejected the request because the caller exceeded a rate limit / quota.</summary>
    RateLimited = 5,

    /// <summary>The request was malformed or violated the provider contract.</summary>
    InvalidRequest = 6,

    /// <summary>The provider is unavailable (HTTP 5xx, maintenance window, circuit broken upstream).</summary>
    ProviderUnavailable = 7,

    /// <summary>The provider explicitly rejected a well-formed request for a business reason (e.g. validation failure on their side).</summary>
    ProviderRejected = 8,

    /// <summary>The requested resource was not found at the provider.</summary>
    NotFound = 9,

    /// <summary>The request conflicts with the current state of the provider resource.</summary>
    Conflict = 10,

    /// <summary>Request or response could not be serialized/deserialized against the provider contract.</summary>
    SerializationError = 11,

    /// <summary>An unclassified error. Use sparingly; prefer mapping to a more specific category.</summary>
    Unknown = 99
}
