using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.ChangeNatinalCode;

internal sealed class ChangeNatinalCodeEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(EndpointUrls.SendItemsInfoForChangeNatinalCode, (
            [FromServices] ISender sender,
            [FromBody] LegalPersonReviewRequest model,
            CancellationToken cancellationToken) =>
        {
            return sender.Send(new ChangeNatinalCodeCommand(model), cancellationToken);
        }).WithTags(EndpointTags.SabteAsnadVaAmlak);
    }
}
