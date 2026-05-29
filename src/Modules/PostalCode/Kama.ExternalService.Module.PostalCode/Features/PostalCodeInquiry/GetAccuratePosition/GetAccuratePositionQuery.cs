using Kama.Application.Messaging;
using Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.Shared;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.GetAccuratePosition;

internal sealed record GetAccuratePositionQuery(string PostalCode) : IQuery<PostalCodePosition>;
