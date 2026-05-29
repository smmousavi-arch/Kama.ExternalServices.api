using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.GetInquiryByNationalCode.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.Shared;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.ActiveNatinalCode;

internal sealed record ActiveNatinalCodeCommand(LegalPersonReviewRequest Model) : ILegalPersonReviewCommand;

internal sealed class ActiveNatinalCodeCommandHandler(ISabteAsnadVaAmlakService service)
    : LegalPersonReviewCommandHandler(service), ICommandHandler<ActiveNatinalCodeCommand, LegalPersonReviewResult>
{
    public Task<Result<LegalPersonReviewResult>> Handle(ActiveNatinalCodeCommand request, CancellationToken cancellationToken) =>
        ExecuteAsync(LegalPersonReviewOperation.Active, request.Model, cancellationToken);
}

internal sealed class ActiveNatinalCodeCommandValidator : LegalPersonReviewCommandValidator<ActiveNatinalCodeCommand>;
