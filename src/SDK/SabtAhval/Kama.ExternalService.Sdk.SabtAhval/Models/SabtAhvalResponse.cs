namespace Kama.ExternalService.Sdk.SabtAhval.Models;

/// <summary>Wraps the outcome of a SabtAhval API call.</summary>
public sealed class SabtAhvalResponse<T>
{
    private SabtAhvalResponse() { }

    public bool IsSuccess { get; private init; }

    /// <summary>The response payload. Non-null when <see cref="IsSuccess"/> is true.</summary>
    public T? Data { get; private init; }

    public string? ErrorCode { get; private init; }
    public string? ErrorMessage { get; private init; }

    public static SabtAhvalResponse<T> Success(T data) =>
        new() { IsSuccess = true, Data = data };

    public static SabtAhvalResponse<T> Failure(string errorCode, string errorMessage) =>
        new() { IsSuccess = false, ErrorCode = errorCode, ErrorMessage = errorMessage };
}
