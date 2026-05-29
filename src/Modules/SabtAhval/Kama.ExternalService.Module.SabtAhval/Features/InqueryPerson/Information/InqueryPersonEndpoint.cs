using Kama.ExternalService.Module.SabtAhval.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryPerson.Information;

internal sealed class InqueryPersonEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(EndpointUrls.PersonInquery, (
            [FromServices] ISender sender,
            [FromRoute] string nationalCode,
            [FromQuery] DateOnly birthDate) =>
        {
            return sender.Send(new InqueryPersonQuery(nationalCode, birthDate));
        }).WithTags(EndpointTags.Inquery);
    }
}
