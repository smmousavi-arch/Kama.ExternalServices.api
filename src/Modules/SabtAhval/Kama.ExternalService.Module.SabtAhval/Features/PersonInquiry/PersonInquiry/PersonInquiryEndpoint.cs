using Kama.ExternalService.Module.SabtAhval.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.SabtAhval.Features.PersonInquiry.Information;

internal sealed class PersonInquiryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(EndpointUrls.PersonInquiry, (
            [FromServices] ISender sender,
            [FromRoute] string nationalCode,
            [FromQuery] DateOnly birthDate) =>
        {
            return sender.Send(new PersonInquiryQuery(nationalCode, birthDate));
        }).WithTags(EndpointTags.SabteAhval);
    }
}
