using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.BonyadShahid.Features.Inquiry.Shared;

namespace Kama.ExternalService.Module.BonyadShahid.Features.Inquiry.GetInquiry;

internal sealed class GetInquiryQueryHandler(IBonyadShahidService bonyadShahidService)
    : IQueryHandler<GetInquiryQuery, BonyadShahidInquiryResult>
{
    public async Task<Result<BonyadShahidInquiryResult>> Handle(GetInquiryQuery request, CancellationToken cancellationToken)
    {
        return await bonyadShahidService.GetInquiryAsync(request.NationalCode, cancellationToken);
    }
}
