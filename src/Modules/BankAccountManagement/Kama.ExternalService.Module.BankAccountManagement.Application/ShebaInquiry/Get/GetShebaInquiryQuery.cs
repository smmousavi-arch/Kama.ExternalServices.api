using Kama.Application.Messaging;

namespace Kama.ExternalService.Module.BankAccountManagement.Application.ShebaInquiry.Get;

public sealed record GetShebaInquiryQuery(
    string NationalCode,
    string ShebaId) : IQuery<ShebaInquiryResponse>;
