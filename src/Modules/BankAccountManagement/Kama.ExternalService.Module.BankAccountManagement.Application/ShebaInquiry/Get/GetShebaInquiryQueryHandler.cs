using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.BankAccountManagement.Domain.ShebaInquiry;

namespace Kama.ExternalService.Module.BankAccountManagement.Application.ShebaInquiry.Get;

internal sealed class GetShebaInquiryQueryHandler(IShebaInquiryRepository repository)
    : IQueryHandler<GetShebaInquiryQuery, ShebaInquiryResponse>
{
    public async Task<Result<ShebaInquiryResponse>> Handle(
        GetShebaInquiryQuery request,
        CancellationToken cancellationToken)
    {
        Result<ShebaInquiryEntity> result = await repository.GetAsync(
            request.NationalCode,
            request.ShebaId,
            cancellationToken);

        if (!result.IsSuccess)
        {
            return Result.Failure<ShebaInquiryResponse>(result.Error);
        }

        return Result.Success(ShebaInquiryResponse.FromEntity(result.Data));
    }
}
