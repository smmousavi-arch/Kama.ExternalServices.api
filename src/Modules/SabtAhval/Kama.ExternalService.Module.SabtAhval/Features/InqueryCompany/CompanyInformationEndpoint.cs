using Kama.ExternalService.Module.SabtAhval.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryCompany;

internal sealed class CompanyInformationEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(EndpointUrls.CompanyInquiry, (
            [FromServices] ISender sender,
            [FromRoute] string nationalCode) =>
        {
            return sender.Send(new CompanyInformationQuery(nationalCode));
        }).WithTags(EndpointTags.CompanyValidation);
    }
}
