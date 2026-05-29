using Kama.Application.Messaging;
using Kama.ExternalService.Module.BonyadShahid.Features.Inquiry.Shared;

namespace Kama.ExternalService.Module.BonyadShahid.Features.Inquiry.GetInquiry;

internal sealed record GetInquiryQuery(string NationalCode) : IQuery<BonyadShahidInquiryResult>;
