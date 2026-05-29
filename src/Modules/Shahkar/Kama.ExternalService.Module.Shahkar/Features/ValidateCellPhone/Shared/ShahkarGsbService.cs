using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Module.Shahkar.Features.ValidateCellPhone.Shared;

internal sealed class ShahkarGsbService(
    IHttpClientFactory httpClientFactory,
    IOptionsMonitor<ShahkarOptions> optionsMonitor,
    ILogger<ShahkarGsbService> logger) : IShahkarService
{
    private const string ErrorMessage = "مشکلی در استعلام اطلاعات وجود دارد،لطفا با راهبر سامانه تماس بگیرید.";
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public async Task<Result> ValidateAsync(
        string nationalCode,
        string cellPhone,
        CancellationToken cancellationToken)
    {
        try
        {
            using HttpClient client = CreateClient();
            string json = JsonSerializer.Serialize(new { identificationNo = nationalCode, serviceNumber = cellPhone });
            using StringContent content = new(json, Encoding.UTF8, "application/json");
            using HttpResponseMessage response = await client.PostAsync(string.Empty, content, cancellationToken);
            response.EnsureSuccessStatusCode();

            string responseString = await response.Content.ReadAsStringAsync(cancellationToken);
            ShahkarGsbResponse? result = JsonSerializer.Deserialize<ShahkarGsbResponse>(responseString, JsonOptions);

            return ValidateResponse(result);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, nameof(ShahkarGsbService));
            return Result.Failure(new Error(((int)ex.StatusCode.GetValueOrDefault(HttpStatusCode.NoContent)).ToString(), ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(ShahkarGsbService));
            return Result.Failure(Error.Problem("-1", ErrorMessage));
        }
    }

    private Result ValidateResponse(ShahkarGsbResponse? result)
    {
        if (result is null)
        {
            return Result.Failure(Error.InquiryError("-1", ErrorMessage));
        }

        if (result.Response != 200 && result.Response != 600)
        {
            logger.LogError("Shahkar GSB error: {Comment}", result.Comment);
            return Result.Failure(Error.InquiryError("-1",
                string.IsNullOrEmpty(result.Comment) ? "شماره موبایل مورد تایید نیست." : result.Comment));
        }

        return Result.Success();
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            using HttpClient client = CreateClient();
            using HttpResponseMessage response = await client.GetAsync(string.Empty, cancellationToken);
            return response.IsSuccessStatusCode
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(ShahkarGsbService));
            return HealthCheckResult.Unhealthy();
        }
    }

    private HttpClient CreateClient()
    {
        ShahkarOptions options = optionsMonitor.CurrentValue;
        HttpClient client = httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(options.GsbEndpoint);
        string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{options.GsbUsername}:{options.GsbPassword}"));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
        client.DefaultRequestHeaders.Add("ext_username", options.Username);
        client.DefaultRequestHeaders.Add("ext_password", options.Password);
        return client;
    }

    private sealed class ShahkarGsbResponse
    {
        public int Response { get; set; }
        public string? Comment { get; set; }
    }
}
