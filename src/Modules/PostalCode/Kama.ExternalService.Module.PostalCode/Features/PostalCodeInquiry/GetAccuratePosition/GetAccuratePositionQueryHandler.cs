using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.Shared;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.GetAccuratePosition;

internal sealed class GetAccuratePositionQueryHandler(IPostalCodeService postalCodeService)
    : IQueryHandler<GetAccuratePositionQuery, PostalCodePosition>
{
    public Task<Result<PostalCodePosition>> Handle(GetAccuratePositionQuery request, CancellationToken cancellationToken)
    {
        return postalCodeService.GetAccuratePositionAsync(request.PostalCode, cancellationToken);
    }
}
