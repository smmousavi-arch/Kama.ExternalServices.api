using Kama.ExternalService.Module.SabtAhval.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.SabtAhval.Features.PersonInquiry.PersonImage;

internal sealed class GetPersonImageEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(EndpointUrls.PersonImage, (
            [FromServices] ISender sender,
            [FromRoute] string nationalCode,
            [FromQuery] string serialNumber) =>
        {
            return sender.Send(new GetPersonImageQuery(nationalCode, serialNumber));
        }).WithTags(EndpointTags.SabteAhval);
    }
}
