using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Kama.ExternalService.Module.SabtAhval.Features.PersonInquiry.Shared;

internal interface ISabteAhvalService : IHealthCheck
{
    Task<Result<PersonInformation>> GetInformationAsync(
        string nationalCode,
        DateOnly birthDate,
        CancellationToken cancellationToken);

    Task<Result<byte[]>> GetImageAsync(
        string nationalCode,
        string serialNumber,
        CancellationToken cancellationToken);
}
