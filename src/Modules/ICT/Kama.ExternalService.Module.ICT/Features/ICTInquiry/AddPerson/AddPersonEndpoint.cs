using Kama.ExternalService.Module.ICT.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.AddPerson;

internal sealed class AddPersonEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(EndpointUrls.AddPerson, (
            [FromServices] ISender sender,
            [FromBody] AddPersonRequest request,
            CancellationToken cancellationToken) =>
        {
            return sender.Send(new AddPersonCommand(
                request.Id,
                request.FirstName,
                request.LastName,
                request.NationalCode,
                request.Code,
                request.OrganName,
                request.OrganCode,
                request.PostTitle), cancellationToken);
        }).WithTags(EndpointTags.ICT);
    }
}

internal sealed class AddPersonRequest
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string NationalCode { get; set; } = "";
    public long Code { get; set; }
    public string OrganName { get; set; } = "";
    public string OrganCode { get; set; } = "";
    public string? PostTitle { get; set; }
}
