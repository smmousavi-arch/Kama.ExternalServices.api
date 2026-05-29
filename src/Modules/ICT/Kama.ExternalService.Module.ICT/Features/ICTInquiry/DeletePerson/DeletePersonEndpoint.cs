using Kama.ExternalService.Module.ICT.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.DeletePerson;

internal sealed class DeletePersonEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete(EndpointUrls.DeletePerson, (
            [FromServices] ISender sender,
            [FromRoute] string code,
            CancellationToken cancellationToken) =>
        {
            return sender.Send(new DeletePersonCommand(code), cancellationToken);
        }).WithTags(EndpointTags.ICT);
    }
}
