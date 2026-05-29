using Kama.ExternalService.Module.SabteAsnadVaAmlak.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.IsManager;

internal sealed class IsManagerEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(EndpointUrls.IsManager, (
            [FromServices] ISender sender,
            [FromRoute] string nationalCode,
            CancellationToken cancellationToken) =>
        {
            return sender.Send(new IsManagerQuery(nationalCode), cancellationToken);
        }).WithTags(EndpointTags.SabteAsnadVaAmlak);
    }
}
