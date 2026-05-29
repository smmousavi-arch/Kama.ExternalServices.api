using Kama.ExternalService.Module.Shahkar.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.Shahkar.Features.ValidateCellPhone;

internal sealed class ValidateCellPhoneEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(EndpointUrls.ValidateCellPhone, (
            [FromServices] ISender sender,
            [FromRoute] string nationalCode,
            [FromRoute] string cellPhone) =>
        {
            return sender.Send(new ValidateCellPhoneQuery(nationalCode, cellPhone));
        }).WithTags(EndpointTags.CellPhoneValidation);
    }
}
