using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.ICT.Features.ICTInquiry.Shared;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.GetParticipateDailyFromGateway;

internal sealed record GetParticipateDailyFromGatewayQuery(DateOnly Date) : IQuery<IReadOnlyList<IctParticipateDaily>>;
