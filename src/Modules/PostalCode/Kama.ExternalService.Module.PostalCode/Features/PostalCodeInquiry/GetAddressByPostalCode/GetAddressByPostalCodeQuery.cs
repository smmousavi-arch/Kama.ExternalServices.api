using Kama.Application.Messaging;
using Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.Shared;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.GetAddressByPostalCode;

internal sealed record GetAddressByPostalCodeQuery(string PostalCode) : IQuery<PostalCodeAddress>;
