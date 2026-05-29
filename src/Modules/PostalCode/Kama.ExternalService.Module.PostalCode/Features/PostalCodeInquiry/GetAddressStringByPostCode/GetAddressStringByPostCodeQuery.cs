using Kama.Application.Messaging;
using Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.Shared;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.GetAddressStringByPostCode;

internal sealed record GetAddressStringByPostCodeQuery(string PostalCode) : IQuery<PostalCodeAddressString>;
