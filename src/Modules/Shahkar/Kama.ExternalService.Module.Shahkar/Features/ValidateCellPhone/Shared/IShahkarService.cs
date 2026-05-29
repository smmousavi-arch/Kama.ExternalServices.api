using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Kama.ExternalService.Module.Shahkar.Features.ValidateCellPhone.Shared;

internal interface IShahkarService : IHealthCheck
{
    Task<Result> ValidateAsync(string nationalCode, string cellPhone, CancellationToken cancellationToken);
}
