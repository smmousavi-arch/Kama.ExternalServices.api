using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.DocumentFlowChange.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.GetInquiryByNationalCode.Shared;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.DocumentFlowChange;

internal sealed record DocumentFlowChangeQuery(DateTime? InquiryDate) : IQuery<DocumentFlowChangeResult>;

internal sealed class DocumentFlowChangeQueryHandler(ISabteAsnadVaAmlakService service)
    : IQueryHandler<DocumentFlowChangeQuery, DocumentFlowChangeResult>
{
    public Task<Result<DocumentFlowChangeResult>> Handle(DocumentFlowChangeQuery request, CancellationToken cancellationToken) =>
        service.DocumentFlowChangeAsync(request.InquiryDate, cancellationToken);
}
