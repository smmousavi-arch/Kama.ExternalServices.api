using Kama.Application.Messaging;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.ValidatePostalCodeFormat;

internal sealed record ValidatePostalCodeFormatQuery(string PostalCode) : IQuery<bool>;
