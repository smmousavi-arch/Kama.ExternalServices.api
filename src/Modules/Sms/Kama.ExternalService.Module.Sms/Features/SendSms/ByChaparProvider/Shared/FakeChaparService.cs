using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByChaparProvider.Shared;

internal sealed class FakeChaparService : IChaparService
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(HealthCheckResult.Healthy());
    }

    public Task<Result> SendAsync(string nationalCode, ChaparRequestType requestType, string message, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}
