using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByMagfaProvider.Shared;

internal sealed class FakeMagfaService : IMagfaService
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(HealthCheckResult.Healthy());
    }

    public Task<Result> SendAsync(List<string> cellPhones, List<string> messages, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}

