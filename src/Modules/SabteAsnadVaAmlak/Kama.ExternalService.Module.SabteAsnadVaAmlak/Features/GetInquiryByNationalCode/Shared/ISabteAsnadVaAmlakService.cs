using Kama.Domain;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.DocumentFlowChange.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.IsManager.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.Shared;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.GetInquiryByNationalCode.Shared;

internal enum LegalPersonReviewOperation
{
    Request,
    Review,
    Change,
    Suspend,
    RemoveSuspend,
    Active,
    DeActive
}

internal interface ISabteAsnadVaAmlakService : IHealthCheck
{
    Task<Result<GetInquiryByNationalCodeResult>> GetInquiryByNationalCodeAsync(
        string nationalCode,
        string? name,
        CancellationToken cancellationToken);

    Task<Result<LegalPersonReviewResult>> SendItemsInfoForLegalPersonReviewAsync(
        LegalPersonReviewOperation operation,
        LegalPersonReviewRequest model,
        CancellationToken cancellationToken);

    Task<Result<IsManagerResult>> IsManagerAsync(
        string nationalCode,
        CancellationToken cancellationToken);

    Task<Result<DocumentFlowChangeResult>> DocumentFlowChangeAsync(
        DateTime? inquiryDate,
        CancellationToken cancellationToken);
}
