using Kama.ExternalService.Module.BankAccountManagement.Application.ShebaInquiry.GetList;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.BankAccountManagement.Presentation.Endpoints;

internal sealed class GetShebaInquiryListEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(EndpointUrls.GetShebaInquiryList, async (
            [FromServices] ISender sender,
            [FromBody] GetShebaInquiryListRequest request) =>
        {
            var items = request.Items
                .Select(i => new ShebaInquiryItemRequest
                {
                    NationalId = i.NationalCode,
                    ShebaId = i.ShebaId
                })
                .ToList();

            GetShebaInquiryListQuery query = new(items);

            return await sender.Send(query);
        })
        .WithTags(EndpointTags.BankAccountManagement)
        .WithName("GetShebaInquiryList")
        .WithSummary("Get Sheba Inquiry List")
        .WithDescription("Get or create multiple Sheba inquiries with caching and parallel API calls");
    }
}

public sealed class GetShebaInquiryListRequest
{
    public List<ShebaInquiryListItemRequest> Items { get; set; } = [];
}

public sealed class ShebaInquiryListItemRequest
{
    public string NationalCode { get; set; } = string.Empty;
    public string ShebaId { get; set; } = string.Empty;
}
