using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.RequestNatinalCode;

internal sealed class RequestNatinalCodeEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(EndpointUrls.SendItemsInfoForRequestNatinalCode, (
            [FromServices] ISender sender,
            [FromBody] LegalPersonReviewRequest model,
            CancellationToken cancellationToken) =>
        {
            return sender.Send(new RequestNatinalCodeCommand(model), cancellationToken);
        }).WithTags(EndpointTags.SabteAsnadVaAmlak);
    }
}
