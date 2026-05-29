using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Module.CentralBank.ShebaInquiry.Shared;

internal sealed class CentralBankService(
    IHttpClientFactory httpClientFactory,
    IOptionsMonitor<CentralBankOptions> options,
    ILogger<CentralBankService> logger) : ICentralBankService
{
    private const string CustomerHasShebaIdEndpoint = "gateway/ctx/gw/Sayah/1.0/CustomerHasShebaId";

    public async Task<Result<ShebaInquiryResult>> CustomerHasShebaIdAsync(
        AccountOwnerType accountOwnerType,
        string nationalId,
        string? legalId,
        string shebaId,
        CancellationToken cancellationToken)
    {
        ShebaInquiryResult result = new();

        try
        {
            CustomerHasShebaIdRequest requestContent = new()
            {
                AccountOwnerType = ((byte)accountOwnerType).ToString(),
                NationalId = nationalId,
                LegalId = legalId ?? "0",
                ShebaId = shebaId
            };

            using HttpClient client = httpClientFactory.CreateClient("CentralBank");
            using HttpRequestMessage request = new(HttpMethod.Post, CustomerHasShebaIdEndpoint);

            request.Headers.Add("bundle-id", options.CurrentValue.BundleId);
            request.Headers.Add("USER_KEY", options.CurrentValue.UserKey);
            request.Headers.Add("X_Authorization", $"Basic {options.CurrentValue.Authorization}");

            string jsonContent = JsonSerializer.Serialize(requestContent);
            request.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.SendAsync(request, cancellationToken);

            // Extract X-Trace-Id from response headers
            if (response.Headers.TryGetValues("X-Trace-Id", out IEnumerable<string>? traceIdValues))
            {
                result.XTraceId = traceIdValues.FirstOrDefault();
            }

            if (!response.IsSuccessStatusCode)
            {
                result.StatusCode = (int)response.StatusCode;
                result.Message = response.ReasonPhrase;

                return Result.Failure(result, Error.InquiryError(
                    result.StatusCode.ToString(),
                    "����? �� �� ���?� ��� �ј�? ��?��� ��ϡ ���� ��? ��� ���� ������� Ȑ?�?�."));
            }

            string responseString = await response.Content.ReadAsStringAsync(cancellationToken);
            CentralBankResponse? responseJson = JsonSerializer.Deserialize<CentralBankResponse>(responseString);

            if (responseJson is null)
            {
                return Result.Failure(result, Error.InquiryError(
                    "500",
                    "����? �� �� ���?� ��� �ј�? ��?��� ��ϡ ���� ��? ��� ���� ������� Ȑ?�?�."));
            }

            result.StatusCode = responseJson.Result?.Status?.StatusCode ?? 0;
            result.Message = responseJson.Result?.Status?.Message;

            if (responseJson.Result?.Data?.CustomerHasShebaIdResponse?.CustomerHasShebaIdResult is null)
            {
                return Result.Failure(result, Error.InquiryError(
                    responseJson.Status?.StatusCode.ToString() ?? "500",
                    "����? �� �� ���?� ��� �ј�? ��?��� ��ϡ ���� ��? ��� ���� ������� Ȑ?�?�."));
            }

            CustomerHasShebaIdResultDto shebaResult = responseJson.Result.Data.CustomerHasShebaIdResponse.CustomerHasShebaIdResult;

            if (bool.TryParse(shebaResult.HasError, out bool hasError) && hasError)
            {
                return HandleErrorResponse(shebaResult, result);
            }

            if (bool.TryParse(shebaResult.ReturnValue, out bool isValid))
            {
                result.IsValid = isValid;
            }

            return Result.Success(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error calling Central Bank CustomerHasShebaId service");

            result.StatusCode = 500;
            result.Message = "���? ����? ����";

            return Result.Failure(result, Error.Failure("500", $"��� ��������: {ex.Message}"));
        }
    }

    private static Result<ShebaInquiryResult> HandleErrorResponse(
        CustomerHasShebaIdResultDto shebaResult,
        ShebaInquiryResult result)
    {
        List<ErrorWrapperDto> errors = shebaResult.Errors ?? [];

        if (errors.Any(e => e.Error?.ErrorCd == "300"))
        {
            result.ErrorCode = 300;
            result.ErrorDescription = "������ �� ��� �ј�? �� ���? �������� ����� ���?ϡ �� ��?� �� ���?� ���� Ȑ?�?�.";
        }
        else if (errors.Any(e => e.Error?.ErrorCd == "27"))
        {
            result.ErrorCode = 27;
            result.ErrorDescription = "��� ���� �� ������� �� �?� ��� ��? ���?�.";
        }
        else if (errors.Any(e => e.Error?.ErrorCd == "200"))
        {
            result.ErrorCode = 200;
            result.ErrorDescription = "����� ������� �� �?� ��� �?��� �� �� ���� ���.";
        }
        else if (errors.Any(e => e.Error?.ErrorCd == "30"))
        {
            result.ErrorCode = 30;
            string errorCodes = string.Join(", ", errors.Where(e => e.Error?.ErrorCd == "30").Select(e => e.Error?.ErrorDsc ?? e.Error?.ErrorCd));
            result.ErrorDescription = $"���� ������� ����? �� ����� ���??�. ({errorCodes})";
        }
        else if (errors.Any(e => e.Error?.ErrorCd == "11"))
        {
            result.ErrorCode = 11;
            string errorCodes = string.Join(", ", errors.Where(e => e.Error?.ErrorCd == "11").Select(e => e.Error?.ErrorDsc ?? e.Error?.ErrorCd));
            result.ErrorDescription = $"���� ������� ����? ������ ���. ({errorCodes})";
        }
        else if (errors.Any(e => e.Error?.ErrorCd == "103"))
        {
            result.ErrorCode = 103;
            result.ErrorDescription = "�� ������� ��? ����?� ����? ?��� ���.";
        }
        else
        {
            result.ErrorCode = -400;
            result.ErrorDescription = "���? ������ - ���? ���� ��� ���?� ���� ���.";
        }

        return Result.Failure(result, Error.InquiryError(
            result.ErrorCode?.ToString() ?? "-400",
            result.ErrorDescription ?? "���? ������"));
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using HttpClient client = httpClientFactory.CreateClient("CentralBank");
            _ = await client.GetAsync(string.Empty, cancellationToken);
            return HealthCheckResult.Healthy();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in Central Bank health check");
            return HealthCheckResult.Unhealthy();
        }
    }

    #region Request/Response DTOs

    private sealed class CustomerHasShebaIdRequest
    {
        [JsonPropertyName("accountOwnerType")]
        public string AccountOwnerType { get; set; } = string.Empty;

        [JsonPropertyName("nationalId")]
        public string NationalId { get; set; } = string.Empty;

        [JsonPropertyName("legalId")]
        public string LegalId { get; set; } = string.Empty;

        [JsonPropertyName("shebaId")]
        public string ShebaId { get; set; } = string.Empty;
    }

    private sealed class CentralBankResponse
    {
        [JsonPropertyName("result")]
        public ResultDto? Result { get; set; }

        [JsonPropertyName("status")]
        public StatusDto? Status { get; set; }
    }

    private sealed class ResultDto
    {
        [JsonPropertyName("data")]
        public DataDto? Data { get; set; }

        [JsonPropertyName("status")]
        public StatusDto? Status { get; set; }
    }

    private sealed class DataDto
    {
        [JsonPropertyName("CustomerHasShebaIdResponse")]
        public CustomerHasShebaIdResponseDto? CustomerHasShebaIdResponse { get; set; }
    }

    private sealed class CustomerHasShebaIdResponseDto
    {
        [JsonPropertyName("CustomerHasShebaIdResult")]
        public CustomerHasShebaIdResultDto? CustomerHasShebaIdResult { get; set; }
    }

    private sealed class CustomerHasShebaIdResultDto
    {
        [JsonPropertyName("Errors")]
        public List<ErrorWrapperDto>? Errors { get; set; }

        [JsonPropertyName("ReturnValue")]
        public string? ReturnValue { get; set; }

        [JsonPropertyName("HasError")]
        public string? HasError { get; set; }
    }

    private sealed class ErrorWrapperDto
    {
        [JsonPropertyName("Error")]
        public ErrorDto? Error { get; set; }
    }

    private sealed class ErrorDto
    {
        [JsonPropertyName("ErrorCd")]
        public string? ErrorCd { get; set; }

        [JsonPropertyName("ErrorDsc")]
        public string? ErrorDsc { get; set; }
    }

    private sealed class StatusDto
    {
        [JsonPropertyName("statusCode")]
        public int StatusCode { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; }
    }

    #endregion
}
