using Kama.ExternalService.Module.PostalCode.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.GetAddressStringByPostCode;

internal sealed class GetAddressStringByPostCodeEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(EndpointUrls.GetAddressStringByPostCode, (
            [FromServices] ISender sender,
            [FromRoute] string postalCode) =>
        {
            return sender.Send(new GetAddressStringByPostCodeQuery(postalCode));
        }).WithTags(EndpointTags.PostalCode);
    }
}
