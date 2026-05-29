using Kama.Application.Messaging;
using Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.Shared;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.ValidatePostalCodes;

internal sealed record ValidatePostalCodesQuery(IReadOnlyList<string> PostalCodes) : IQuery<IReadOnlyList<PostalCodeValidationItem>>;
