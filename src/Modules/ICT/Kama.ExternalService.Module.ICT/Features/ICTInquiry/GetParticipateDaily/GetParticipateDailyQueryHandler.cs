using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.ICT.Features.ICTInquiry.Shared;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.GetParticipateDaily;

internal sealed class GetParticipateDailyQueryHandler(IIctService ictService)
    : IQueryHandler<GetParticipateDailyQuery, IReadOnlyList<IctParticipateDaily>>
{
    public Task<Result<IReadOnlyList<IctParticipateDaily>>> Handle(GetParticipateDailyQuery request, CancellationToken cancellationToken)
        => ictService.GetParticipateDailyAsync(request.Date, cancellationToken);
}
