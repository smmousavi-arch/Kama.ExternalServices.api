using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryPerson.Shared;

internal interface IPersonInformationService : IHealthCheck
{
    Task<Result<PersonInformation>> GetInformationAsync(
        string nationalCode,
        DateOnly birthDate,
        CancellationToken cancellationToken);

    Task<Result<byte[]>> GetPictureAsync(
        string nationalCode,
        string serialNumber,
        CancellationToken cancellationToken);
}
