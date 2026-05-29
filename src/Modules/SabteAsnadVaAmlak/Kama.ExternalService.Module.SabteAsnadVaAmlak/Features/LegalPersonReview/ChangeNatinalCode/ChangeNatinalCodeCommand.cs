using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.GetInquiryByNationalCode.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.Shared;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.ChangeNatinalCode;

internal sealed record ChangeNatinalCodeCommand(LegalPersonReviewRequest Model) : ILegalPersonReviewCommand;

internal sealed class ChangeNatinalCodeCommandHandler(ISabteAsnadVaAmlakService service)
    : LegalPersonReviewCommandHandler(service), ICommandHandler<ChangeNatinalCodeCommand, LegalPersonReviewResult>
{
    public Task<Result<LegalPersonReviewResult>> Handle(ChangeNatinalCodeCommand request, CancellationToken cancellationToken) =>
        ExecuteAsync(LegalPersonReviewOperation.Change, request.Model, cancellationToken);
}

internal sealed class ChangeNatinalCodeCommandValidator : LegalPersonReviewCommandValidator<ChangeNatinalCodeCommand>;
