using System.Text.Json.Serialization;

namespace Kama.ExternalService.Sdk.SabtAhval.Internal;

internal sealed class ApiResult<T>
{
    [JsonPropertyName("data")]
    public T? Data { get; init; }

    [JsonPropertyName("isSuccess")]
    public bool IsSuccess { get; init; }

    [JsonPropertyName("error")]
    public ApiError? Error { get; init; }

    [JsonPropertyName("totalCount")]
    public int TotalCount { get; init; }
}

internal sealed class ApiError
{
    [JsonPropertyName("code")]
    public string Code { get; init; } = "";

    [JsonPropertyName("description")]
    public string Description { get; init; } = "";

    [JsonPropertyName("type")]
    public int Type { get; init; }
}
