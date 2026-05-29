using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.ICT.Features.ICTInquiry.Shared;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.GetParticipateDailyFromGateway;

internal sealed class GetParticipateDailyFromGatewayQueryHandler(IIctService ictService)
    : IQueryHandler<GetParticipateDailyFromGatewayQuery, IReadOnlyList<IctParticipateDaily>>
{
    public Task<Result<IReadOnlyList<IctParticipateDaily>>> Handle(GetParticipateDailyFromGatewayQuery request, CancellationToken cancellationToken)
        => ictService.GetParticipateDailyFromGatewayAsync(request.Date, cancellationToken);
}
