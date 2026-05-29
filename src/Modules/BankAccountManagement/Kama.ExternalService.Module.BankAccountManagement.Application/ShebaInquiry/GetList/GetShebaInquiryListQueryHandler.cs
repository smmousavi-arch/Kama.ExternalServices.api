using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.BankAccountManagement.Domain.ShebaInquiry;

namespace Kama.ExternalService.Module.BankAccountManagement.Application.ShebaInquiry.GetList;

internal sealed class GetShebaInquiryListQueryHandler(IShebaInquiryRepository repository)
    : IQueryHandler<GetShebaInquiryListQuery, List<ShebaInquiryResponse>>
{
    public async Task<Result<List<ShebaInquiryResponse>>> Handle(
        GetShebaInquiryListQuery request,
        CancellationToken cancellationToken)
    {
        List<ShebaInquiryResponse> responses = [];
        List<ShebaInquiryItemRequest> validItems = [];

        // 1. Validate each item individually
        foreach (ShebaInquiryItemRequest item in request.Items)
        {
            List<string> validationErrors = ShebaInquiryItemValidator.Validate(item);

            if (validationErrors.Count > 0)
            {
                // Add error response for invalid item
                responses.Add(ShebaInquiryResponse.FromValidationError(
                    item.NationalId,
                    item.ShebaId,
                    validationErrors));
            }
            else
            {
                validItems.Add(item);
            }
        }

        // 2. Process valid items through the repository
        if (validItems.Count > 0)
        {
            var domainRequests = validItems
                .Select(item => new ShebaInquiryRequest
                {
                    NationalId = item.NationalId,
                    ShebaId = item.ShebaId
                })
                .ToList();

            Result<List<ShebaInquiryEntity>> result = await repository.GetListAsync(
                domainRequests,
                cancellationToken);

            if (result.IsSuccess)
            {
                responses.AddRange(result.Data
                    .Select(entity => ShebaInquiryResponse.FromEntity(entity)));
            }
        }

        return Result.Success(responses);
    }
}
