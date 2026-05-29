using Kama.ExternalService.Module.ICT.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.EditPerson;

internal sealed class EditPersonEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut(EndpointUrls.EditPerson, (
            [FromServices] ISender sender,
            [FromRoute] long code,
            [FromBody] EditPersonRequest request,
            CancellationToken cancellationToken) =>
        {
            return sender.Send(new EditPersonCommand(
                code,
                request.FirstName,
                request.LastName,
                request.PostTitle), cancellationToken);
        }).WithTags(EndpointTags.ICT);
    }
}

internal sealed class EditPersonRequest
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string? PostTitle { get; set; }
}
