using Kama.ExternalService.Module.BankAccountManagement.Application.ShebaInquiry.Get;
using Kama.ExternalService.Module.BankAccountManagement.Domain.ShebaInquiry;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.BankAccountManagement.Presentation.Endpoints;

internal sealed class GetShebaInquiryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(EndpointUrls.GetShebaInquiry, async (
            [FromServices] ISender sender,
            [FromBody] GetShebaInquiryRequest request) =>
        {
            GetShebaInquiryQuery query = new(
                request.NationalCode,
                request.ShebaId);

            return await sender.Send(query);
        })
        .WithTags(EndpointTags.BankAccountManagement)
        .WithName("GetShebaInquiry")
        .WithSummary("Get Sheba Inquiry")
        .WithDescription("Get or create a Sheba inquiry with caching support");
    }
}

public sealed class GetShebaInquiryRequest
{
    public string NationalCode { get; set; } = string.Empty;
    public string ShebaId { get; set; } = string.Empty;
}
