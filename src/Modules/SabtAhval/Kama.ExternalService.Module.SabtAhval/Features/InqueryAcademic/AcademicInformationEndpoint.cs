using Kama.ExternalService.Module.SabtAhval.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryAcademic;

internal sealed class AcademicInformationEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(EndpointUrls.AcademicInformation, (
            [FromServices] ISender sender,
            [FromRoute] string nationalCode,
            [FromQuery] string trackingCode) =>
        {
            return sender.Send(new AcademicInformationQuery(nationalCode, trackingCode));
        }).WithTags(EndpointTags.AcademicInformation);
    }
}
