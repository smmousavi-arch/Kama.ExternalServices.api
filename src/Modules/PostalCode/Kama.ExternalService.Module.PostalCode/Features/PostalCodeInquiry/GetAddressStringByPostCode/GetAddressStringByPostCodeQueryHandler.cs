using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.Shared;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.GetAddressStringByPostCode;

internal sealed class GetAddressStringByPostCodeQueryHandler(IPostalCodeService postalCodeService)
    : IQueryHandler<GetAddressStringByPostCodeQuery, PostalCodeAddressString>
{
    public Task<Result<PostalCodeAddressString>> Handle(GetAddressStringByPostCodeQuery request, CancellationToken cancellationToken)
    {
        return postalCodeService.GetAddressStringByPostCodeAsync(request.PostalCode, cancellationToken);
    }
}
