namespace Kama.ExternalIntegration.Abstractions.Logging;

/// <summary>
/// A masked and/or hashed snapshot of a request or response payload,
/// recorded on an operational invocation log entry for audit and troubleshooting.
/// Intentionally carries no business-specific properties.
/// </summary>
public sealed record ExternalInvocationSnapshot
{
    /// <summary>MIME content type of the payload (e.g. <c>application/json</c>, <c>text/xml</c>).</summary>
    public string? ContentType { get; init; }

    /// <summary>
    /// The (possibly masked) payload body. May be <c>null</c> when the sink retains only a hash
    /// for size or compliance reasons.
    /// </summary>
    public string? Body { get; init; }

    /// <summary>Deterministic hash of the normalized payload. Useful as a dedup/lookup key.</summary>
    public string? BodyHash { get; init; }

    /// <summary><c>true</c> when sensitive fields in <see cref="Body"/> have been replaced according to the masking policy.</summary>
    public bool IsMasked { get; init; }

    /// <summary><c>true</c> when <see cref="Body"/> is stored encrypted at rest.</summary>
    public bool IsEncrypted { get; init; }

    /// <summary>Size of the original payload (pre-masking, pre-encryption), in bytes.</summary>
    public long? SizeInBytes { get; init; }
}
