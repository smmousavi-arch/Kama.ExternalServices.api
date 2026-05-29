using System.Net.Http.Json;
using System.Text.Json;
using Kama.ExternalService.Sdk.SabtAhval.Internal;
using Kama.ExternalService.Sdk.SabtAhval.Models;

namespace Kama.ExternalService.Sdk.SabtAhval;

internal sealed class SabtAhvalClient : ISabtAhvalClient
{
    private readonly HttpClient _httpClient;

    // JsonPropertyName attributes on ApiResult DTOs make case-insensitive matching unnecessary.
    private static readonly JsonSerializerOptions JsonOptions = new();

    public SabtAhvalClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<SabtAhvalResponse<PersonInformation>> GetPersonInformationAsync(
        string nationalCode,
        DateOnly birthDate,
        CancellationToken cancellationToken = default)
    {
        string url = $"/api/v1/person/{Uri.EscapeDataString(nationalCode)}/inquiry?birthDate={birthDate:yyyy-MM-dd}";
        using HttpResponseMessage response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        return await ParseResponseAsync<PersonInformation>(response, cancellationToken);
    }

    public async Task<SabtAhvalResponse<byte[]>> GetPersonImageAsync(
        string nationalCode,
        string serialNumber,
        CancellationToken cancellationToken = default)
    {
        string url = $"/api/v1/person/{Uri.EscapeDataString(nationalCode)}/image?serialNumber={Uri.EscapeDataString(serialNumber)}";
        using HttpResponseMessage response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        return await ParseResponseAsync<byte[]>(response, cancellationToken);
    }

    private static async Task<SabtAhvalResponse<T>> ParseResponseAsync<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode)
        {
            string body = await response.Content.ReadAsStringAsync(cancellationToken);
            return SabtAhvalResponse<T>.Failure(((int)response.StatusCode).ToString(), body);
        }

        ApiResult<T>? result = await response.Content.ReadFromJsonAsync<ApiResult<T>>(JsonOptions, cancellationToken);

        if (result is null)
        {
            return SabtAhvalResponse<T>.Failure("PARSE_ERROR", "Received an empty or unreadable response from the API.");
        }

        if (!result.IsSuccess)
        {
            return SabtAhvalResponse<T>.Failure(
                result.Error?.Code ?? "UNKNOWN",
                result.Error?.Description ?? "The API returned a failure response.");
        }

        if (result.Data is null)
        {
            return SabtAhvalResponse<T>.Failure("NULL_DATA", "The API returned a success response with no data.");
        }

        return SabtAhvalResponse<T>.Success(result.Data);
    }
}
