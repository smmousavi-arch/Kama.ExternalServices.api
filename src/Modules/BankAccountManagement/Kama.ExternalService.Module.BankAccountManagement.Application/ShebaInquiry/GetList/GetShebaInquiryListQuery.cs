using Kama.Application.Messaging;
using Kama.ExternalService.Module.BankAccountManagement.Domain.ShebaInquiry;

namespace Kama.ExternalService.Module.BankAccountManagement.Application.ShebaInquiry.GetList;

public sealed record GetShebaInquiryListQuery(
    List<ShebaInquiryItemRequest> Items) : IQuery<List<ShebaInquiryResponse>>;

public sealed class ShebaInquiryItemRequest
{
    public AccountOwnerType AccountOwnerType { get; set; }
    public string NationalId { get; set; } = string.Empty;
    public string? LegalId { get; set; }
    public string ShebaId { get; set; } = string.Empty;
}
