using Kama.ExternalService.Module.ICT.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.GetParticipateDailyFromGateway;

internal sealed class GetParticipateDailyFromGatewayEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(EndpointUrls.GetParticipateDailyFromGateway, (
            [FromServices] ISender sender,
            [FromQuery] DateOnly date,
            CancellationToken cancellationToken) =>
        {
            return sender.Send(new GetParticipateDailyFromGatewayQuery(date), cancellationToken);
        }).WithTags(EndpointTags.ICT);
    }
}
