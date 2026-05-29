using Kama.Domain;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.DocumentFlowChange.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.IsManager.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.Shared;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.GetInquiryByNationalCode.Shared;

internal sealed class SabteAsnadVaAmlakFakeService : ISabteAsnadVaAmlakService
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default) =>
        Task.FromResult(HealthCheckResult.Healthy());

    public Task<Result<GetInquiryByNationalCodeResult>> GetInquiryByNationalCodeAsync(
        string nationalCode,
        string? name,
        CancellationToken cancellationToken)
    {
        GetInquiryByNationalCodeResult result = new()
        {
            NationalCode = nationalCode,
            Name = name ?? "شخصیت حقوقی تستی",
            AddressDesc = "تهران، خیابان آزادی",
            EstablishmentDate = "1390/01/01",
            RegisterDate = "1390/01/01",
            RegisterNumber = "12345",
            PostCode = "1234567890"
        };
        return Task.FromResult(Result.Success(result));
    }

    public Task<Result<LegalPersonReviewResult>> SendItemsInfoForLegalPersonReviewAsync(
        LegalPersonReviewOperation operation,
        LegalPersonReviewRequest model,
        CancellationToken cancellationToken)
    {
        LegalPersonReviewResult result = new()
        {
            PursuitNumber = $"FAKE-{operation}-{Guid.NewGuid():N}".ToUpperInvariant()[..18],
            TheCLPLegalPerson = new LegalPersonInfo { NationalCode = model.NationalCode },
            XTraceID = Guid.NewGuid().ToString("N")
        };
        return Task.FromResult(Result.Success(result));
    }

    public Task<Result<IsManagerResult>> IsManagerAsync(string nationalCode, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success(new IsManagerResult
        {
            IsManager = IsManagerStatus.خیر,
            XTraceID = Guid.NewGuid().ToString("N")
        }));

    public Task<Result<DocumentFlowChangeResult>> DocumentFlowChangeAsync(DateTime? inquiryDate, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success(new DocumentFlowChangeResult
        {
            Result = new DocumentFlowChangeOperationResult { Successful = true, Code = "1000", Message = "OK" },
            TheReviewList = [],
            XTraceID = Guid.NewGuid().ToString("N")
        }));
}
