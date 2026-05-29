using Kama.ExternalService.Module.CentralBank.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.CentralBank.ShebaInquiry;

internal sealed class ShebaInquiryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet($"/api/v1/central-bank/{{nationalCode}}/sheba-inquiry", async (
            [FromServices] ISender sender,
            [FromRoute] string nationalCode,
            [FromQuery] string shebaId) =>
        {
            ShebaInquiryCommand command = new(
                nationalCode,
                shebaId);

            return await sender.Send(command);
        })
        .WithTags(EndpointTags.CentralBank)
        .WithName("ShebaInquiry")
        .WithSummary("Sheba Inquiry")
        .WithDescription("Verify if a Sheba number belongs to a person with the given national code");
    }
}
