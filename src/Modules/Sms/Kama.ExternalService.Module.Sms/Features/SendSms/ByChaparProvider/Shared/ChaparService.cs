using System.Security.Cryptography;
using System.Text;
using Flurl;
using Flurl.Http;
using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByChaparProvider.Shared;

internal sealed class ChaparService(
    ILogger<ChaparService> logger,
    IOptionsMonitor<ChaparOptions> options) : IChaparService
{
    public async Task<Result> SendAsync(
        string nationalCode,
        ChaparRequestType requestType,
        string message,
        CancellationToken cancellationToken)
    {
        string refId = GenerateRefId();
        string checksum = ComputeChecksum(refId, requestType, nationalCode, message);

        IFlurlResponse response = await options.CurrentValue.ApiBaseUrl
            .AppendPathSegments(options.CurrentValue.ApiKey, refId, checksum)
            .WithBasicAuth(options.CurrentValue.Username, options.CurrentValue.Password)
            .PostUrlEncodedAsync(new
            {
                message,
                id_type = (int)requestType,
                id_number = nationalCode
            }, cancellationToken: cancellationToken);

        if (!response.ResponseMessage.IsSuccessStatusCode)
        {
            return Result.Failure(Error.Validation("-1", "ارسال پیامک با خطا روبرو شد"));
        }

        ChaparSendSmsResponse result = await response.GetJsonAsync<ChaparSendSmsResponse>();

        if (result.StatusCode == 100 && result.Entries?.RequestId == refId)
        {
            return Result.Success();
        }

        return Result.Failure(Error.Validation(result.StatusCode.ToString(), result.MessageFa ?? "استعلام ناموفق"));
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            await options.CurrentValue.ApiBaseUrl.GetAsync(cancellationToken: cancellationToken);
            return HealthCheckResult.Healthy();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in Chapar health check");
            return HealthCheckResult.Unhealthy();
        }
    }

    private static string GenerateRefId()
    {
        long unixSeconds = new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds();
        int random = Random.Shared.Next(0, 1_000_000);
        return $"11028{unixSeconds}{random:D7}";
    }

    private string ComputeChecksum(string refId, ChaparRequestType requestType, string nationalCode, string message)
    {
        string base64Message = Convert.ToBase64String(Encoding.UTF8.GetBytes(message));
        string raw = $"{refId}#{(int)requestType}#{nationalCode}#{base64Message}#{options.CurrentValue.ChecksumSecret}";
        byte[] hash = SHA1.HashData(Encoding.UTF8.GetBytes(raw));
        return string.Concat(hash.Select(b => b.ToString("x2")));
    }
}
