using Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.Shared;
using Kama.ExternalService.Module.PostalCode.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.ValidatePostalCodes;

internal sealed class ValidatePostalCodesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(EndpointUrls.ValidatePostalCodes, async (
            [FromServices] ISender sender,
            [FromBody] ValidatePostalCodesRequest request) =>
        {
            ValidatePostalCodesQuery query = new(request.PostalCodes);
            return await sender.Send(query);
        }).WithTags(EndpointTags.PostalCode);
    }
}

internal sealed class ValidatePostalCodesRequest
{
    public IReadOnlyList<string> PostalCodes { get; set; } = [];
}
