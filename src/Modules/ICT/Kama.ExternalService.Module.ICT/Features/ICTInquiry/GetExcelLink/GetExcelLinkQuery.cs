using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.ICT.Features.ICTInquiry.Shared;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.GetExcelLink;

internal sealed record GetExcelLinkQuery(DateOnly Date) : IQuery<IctExcelLink>;
