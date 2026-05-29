using Kama.Domain;
using Kama.ExternalService.Module.ICT.Features.ICTInquiry.Shared;
using Kama.ExternalService.Module.ICT.Shared;
using Kama.Presentation.ApiResults;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.GetExcelLink;

internal sealed class GetExcelLinkEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(EndpointUrls.GetExcelLink, async (
            [FromServices] ISender sender,
            [FromQuery] DateOnly date,
            CancellationToken cancellationToken) =>
        {
            Result<IctExcelLink> result = await sender.Send(new GetExcelLinkQuery(date), cancellationToken);
            return result.IsSuccess
                ? Results.File(result.Data.ExcelData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", result.Data.FileName)
                : ApiResults.Problem(result);
        }).WithTags(EndpointTags.ICT);
    }
}
