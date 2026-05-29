using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.Shared;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.GetAddressByPostalCode;

internal sealed class GetAddressByPostalCodeQueryHandler(IPostalCodeService postalCodeService)
    : IQueryHandler<GetAddressByPostalCodeQuery, PostalCodeAddress>
{
    public async Task<Result<PostalCodeAddress>> Handle(GetAddressByPostalCodeQuery request, CancellationToken cancellationToken)
    {
        return await postalCodeService.GetAddressByPostalCodeAsync(request.PostalCode, cancellationToken);
    }
}
