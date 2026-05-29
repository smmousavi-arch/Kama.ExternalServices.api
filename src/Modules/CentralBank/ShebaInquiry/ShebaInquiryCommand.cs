using Kama.Application.Messaging;

namespace Kama.ExternalService.Module.CentralBank.ShebaInquiry;

internal sealed record ShebaInquiryCommand(string NationalCode, string ShebaId) : ICommand<ShebaInquiryResponse>;
