using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Kama.ExternalService.Module.BonyadShahid.Features.Inquiry.Shared;

internal sealed class BonyadShahidFakeService : IBonyadShahidService
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(HealthCheckResult.Healthy());
    }

    public Task<Result<BonyadShahidInquiryResult>> GetInquiryAsync(string nationalCode, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success(new BonyadShahidInquiryResult { ApplicantId = nationalCode }));
    }
}
