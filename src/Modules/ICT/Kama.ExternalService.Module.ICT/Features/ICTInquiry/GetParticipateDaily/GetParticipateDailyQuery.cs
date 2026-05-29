using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.ICT.Features.ICTInquiry.Shared;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.GetParticipateDaily;

internal sealed record GetParticipateDailyQuery(DateOnly Date) : IQuery<IReadOnlyList<IctParticipateDaily>>;
