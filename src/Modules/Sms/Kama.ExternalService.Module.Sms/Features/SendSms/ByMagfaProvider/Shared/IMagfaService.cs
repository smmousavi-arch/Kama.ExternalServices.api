using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByMagfaProvider.Shared;

internal interface IMagfaService : IHealthCheck
{
    Task<Result> SendAsync(List<string> cellPhones, List<string> messages, CancellationToken cancellationToken);
}

