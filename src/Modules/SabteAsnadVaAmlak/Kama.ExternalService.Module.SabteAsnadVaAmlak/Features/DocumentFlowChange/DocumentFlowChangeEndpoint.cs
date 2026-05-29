using Kama.ExternalService.Module.SabteAsnadVaAmlak.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.DocumentFlowChange;

internal sealed class DocumentFlowChangeEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(EndpointUrls.DocumentFlowChange, (
            [FromServices] ISender sender,
            [FromQuery] DateTime? inquiryDate,
            CancellationToken cancellationToken) =>
        {
            return sender.Send(new DocumentFlowChangeQuery(inquiryDate), cancellationToken);
        }).WithTags(EndpointTags.SabteAsnadVaAmlak);
    }
}
