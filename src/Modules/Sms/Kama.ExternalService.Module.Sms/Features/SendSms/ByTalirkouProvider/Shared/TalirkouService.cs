using Flurl.Http;
using Kama.Domain;
using Kama.ExternalService.Module.Sms.Features.SendSms.ByTalirkouProvider.SendSingleMessage;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByTalirkouProvider.Shared;

internal sealed class TalirkouService(
    ILogger<TalirkouService> logger,
    IOptionsMonitor<TalirkouOptions> options) : ITalirkouService
{
    public async Task<Result> SendAsync(
        List<string> cellPhones,
        List<string> messages,
        CancellationToken cancellationToken)
    {
        string? token = await GetTokenAsync();
        if (token is null)
        {
            return Result.Failure(Error.Validation("-1", "دریافت توکن با خطا روبرو شد"));
        }

        IFlurlResponse response = await options.CurrentValue.ApiUrl
            .WithHeader("Authorization", $"Bearer {token}")
            .WithHeader("pid", options.CurrentValue.Pid)
            .PostJsonAsync(new
            {
                login_username = options.CurrentValue.PanelUsername,
                login_password = options.CurrentValue.PanelPassword,
                sender_number = options.CurrentValue.PanelSenderNumber,
                receiver_number = cellPhones,
                note_arr = messages,
                date = "0",
                request_uniqueid = Guid.NewGuid(),
                flash = "no",
                onlysend = "no",
                show_faktor = "no"
            }, cancellationToken: cancellationToken);

        if (!response.ResponseMessage.IsSuccessStatusCode)
        {
            return Result.Failure(Error.Validation("-1", "ارسال پیامک با خطا روبرو شد"));
        }

        TalirkouSendSmsResponse result = await response.GetJsonAsync<TalirkouSendSmsResponse>();

        if (!result.Result.Data.Result)
        {
            return Result.Failure(Error.Validation("-1", result.Result.Status.Message));
        }

        return Result.Success();
    }

    private async Task<string?> GetTokenAsync()
    {
        try
        {
            IFlurlResponse response = await options.CurrentValue.TokenUrl
                .WithHeader("Authorization", $"Basic {options.CurrentValue.ClientCredentials}")
                .PostUrlEncodedAsync(new
                {
                    grant_type = "password",
                    username = options.CurrentValue.Username,
                    password = options.CurrentValue.Password
                });

            TalirkouTokenResponse tokenResponse = await response.GetJsonAsync<TalirkouTokenResponse>();
            return tokenResponse.access_token;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting Talirkou PGSB token");
            return null;
        }
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            await options.CurrentValue.ApiUrl.GetAsync(cancellationToken: cancellationToken);
            return HealthCheckResult.Healthy();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in Talirkou health check");
            return HealthCheckResult.Unhealthy();
        }
    }
}
