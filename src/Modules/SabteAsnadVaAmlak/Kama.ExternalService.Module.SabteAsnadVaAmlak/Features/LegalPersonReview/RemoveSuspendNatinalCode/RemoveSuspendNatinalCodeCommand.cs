using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.GetInquiryByNationalCode.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.Shared;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.RemoveSuspendNatinalCode;

internal sealed record RemoveSuspendNatinalCodeCommand(LegalPersonReviewRequest Model) : ILegalPersonReviewCommand;

internal sealed class RemoveSuspendNatinalCodeCommandHandler(ISabteAsnadVaAmlakService service)
    : LegalPersonReviewCommandHandler(service), ICommandHandler<RemoveSuspendNatinalCodeCommand, LegalPersonReviewResult>
{
    public Task<Result<LegalPersonReviewResult>> Handle(RemoveSuspendNatinalCodeCommand request, CancellationToken cancellationToken) =>
        ExecuteAsync(LegalPersonReviewOperation.RemoveSuspend, request.Model, cancellationToken);
}

internal sealed class RemoveSuspendNatinalCodeCommandValidator : LegalPersonReviewCommandValidator<RemoveSuspendNatinalCodeCommand>;
