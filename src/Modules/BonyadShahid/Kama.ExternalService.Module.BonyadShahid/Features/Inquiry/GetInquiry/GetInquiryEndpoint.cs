using Kama.ExternalService.Module.BonyadShahid.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.BonyadShahid.Features.Inquiry.GetInquiry;

internal sealed class GetInquiryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(EndpointUrls.Inquiry, (
            [FromServices] ISender sender,
            [FromRoute] string nationalCode) =>
        {
            return sender.Send(new GetInquiryQuery(nationalCode));
        }).WithTags(EndpointTags.BonyadShahid);
    }
}
