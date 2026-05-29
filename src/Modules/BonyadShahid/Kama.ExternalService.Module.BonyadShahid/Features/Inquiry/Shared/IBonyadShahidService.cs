using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Kama.ExternalService.Module.BonyadShahid.Features.Inquiry.Shared;

internal interface IBonyadShahidService : IHealthCheck
{
    Task<Result<BonyadShahidInquiryResult>> GetInquiryAsync(string nationalCode, CancellationToken cancellationToken);
}
