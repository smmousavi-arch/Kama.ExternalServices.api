using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.GetInquiryByNationalCode.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.Shared;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.ReviewNatinalCode;

internal sealed record ReviewNatinalCodeCommand(LegalPersonReviewRequest Model) : ILegalPersonReviewCommand;

internal sealed class ReviewNatinalCodeCommandHandler(ISabteAsnadVaAmlakService service)
    : LegalPersonReviewCommandHandler(service), ICommandHandler<ReviewNatinalCodeCommand, LegalPersonReviewResult>
{
    public Task<Result<LegalPersonReviewResult>> Handle(ReviewNatinalCodeCommand request, CancellationToken cancellationToken) =>
        ExecuteAsync(LegalPersonReviewOperation.Review, request.Model, cancellationToken);
}

internal sealed class ReviewNatinalCodeCommandValidator : LegalPersonReviewCommandValidator<ReviewNatinalCodeCommand>;
