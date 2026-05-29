using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.ICT.Features.ICTInquiry.Shared;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.GetExcelLink;

internal sealed class GetExcelLinkQueryHandler(IIctService ictService)
    : IQueryHandler<GetExcelLinkQuery, IctExcelLink>
{
    public Task<Result<IctExcelLink>> Handle(GetExcelLinkQuery request, CancellationToken cancellationToken)
        => ictService.GetExcelLinkAsync(request.Date, cancellationToken);
}
