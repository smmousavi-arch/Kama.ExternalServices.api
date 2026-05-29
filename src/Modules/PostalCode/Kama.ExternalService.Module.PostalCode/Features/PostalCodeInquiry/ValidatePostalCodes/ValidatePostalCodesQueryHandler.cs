using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.Shared;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.ValidatePostalCodes;

internal sealed class ValidatePostalCodesQueryHandler(IPostalCodeService postalCodeService)
    : IQueryHandler<ValidatePostalCodesQuery, IReadOnlyList<PostalCodeValidationItem>>
{
    public Task<Result<IReadOnlyList<PostalCodeValidationItem>>> Handle(ValidatePostalCodesQuery request, CancellationToken cancellationToken)
    {
        return postalCodeService.ValidatePostalCodesAsync(request.PostalCodes, cancellationToken);
    }
}
