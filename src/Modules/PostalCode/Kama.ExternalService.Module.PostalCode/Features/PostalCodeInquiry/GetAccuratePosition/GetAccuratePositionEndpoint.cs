using Kama.ExternalService.Module.PostalCode.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.GetAccuratePosition;

internal sealed class GetAccuratePositionEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(EndpointUrls.GetAccuratePosition, (
            [FromServices] ISender sender,
            [FromRoute] string postalCode) =>
        {
            return sender.Send(new GetAccuratePositionQuery(postalCode));
        }).WithTags(EndpointTags.PostalCode);
    }
}
