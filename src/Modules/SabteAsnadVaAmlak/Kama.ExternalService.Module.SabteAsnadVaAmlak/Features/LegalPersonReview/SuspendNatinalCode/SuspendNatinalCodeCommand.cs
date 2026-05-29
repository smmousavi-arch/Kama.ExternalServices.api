using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.GetInquiryByNationalCode.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.Shared;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.SuspendNatinalCode;

internal sealed record SuspendNatinalCodeCommand(LegalPersonReviewRequest Model) : ILegalPersonReviewCommand;

internal sealed class SuspendNatinalCodeCommandHandler(ISabteAsnadVaAmlakService service)
    : LegalPersonReviewCommandHandler(service), ICommandHandler<SuspendNatinalCodeCommand, LegalPersonReviewResult>
{
    public Task<Result<LegalPersonReviewResult>> Handle(SuspendNatinalCodeCommand request, CancellationToken cancellationToken) =>
        ExecuteAsync(LegalPersonReviewOperation.Suspend, request.Model, cancellationToken);
}

internal sealed class SuspendNatinalCodeCommandValidator : LegalPersonReviewCommandValidator<SuspendNatinalCodeCommand>;
