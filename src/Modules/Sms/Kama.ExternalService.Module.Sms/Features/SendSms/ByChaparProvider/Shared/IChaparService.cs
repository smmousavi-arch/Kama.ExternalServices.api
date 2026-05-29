using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByChaparProvider.Shared;

internal interface IChaparService : IHealthCheck
{
    Task<Result> SendAsync(string nationalCode, ChaparRequestType requestType, string message, CancellationToken cancellationToken);
}
