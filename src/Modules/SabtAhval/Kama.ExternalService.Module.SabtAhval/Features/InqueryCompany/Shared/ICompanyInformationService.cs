using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryCompany.Shared;

internal interface ICompanyInformationService : IHealthCheck
{
    Task<Result<CompanyInformation>> GetInformationAsync(
        string nationalCode,
        CancellationToken cancellationToken);
}
