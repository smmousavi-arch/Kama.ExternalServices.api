using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryAcademic.Shared;

internal interface IAcademicInformationService : IHealthCheck
{
    Task<Result<AcademicInformation>> GetInformationAsync(
        string nationalCode,
        string msrtTrackingCode,
        CancellationToken cancellationToken);
}
