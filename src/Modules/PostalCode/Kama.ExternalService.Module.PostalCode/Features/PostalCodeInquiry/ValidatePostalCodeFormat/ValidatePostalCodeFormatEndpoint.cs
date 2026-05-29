using Kama.ExternalService.Module.PostalCode.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.ValidatePostalCodeFormat;

internal sealed class ValidatePostalCodeFormatEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(EndpointUrls.ValidatePostalCodeFormat, (
            [FromServices] ISender sender,
            [FromRoute] string postalCode) =>
        {
            return sender.Send(new ValidatePostalCodeFormatQuery(postalCode));
        }).WithTags(EndpointTags.PostalCode);
    }
}
