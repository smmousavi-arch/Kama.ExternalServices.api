using Kama.ExternalService.Module.ICT.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.GetParticipateDaily;

internal sealed class GetParticipateDailyEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(EndpointUrls.GetParticipateDaily, (
            [FromServices] ISender sender,
            [FromQuery] DateOnly date,
            CancellationToken cancellationToken) =>
        {
            return sender.Send(new GetParticipateDailyQuery(date), cancellationToken);
        }).WithTags(EndpointTags.ICT);
    }
}
