using FluentValidation;
using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.GetInquiryByNationalCode.Shared;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.Shared;

internal interface ILegalPersonReviewCommand : ICommand<LegalPersonReviewResult>
{
    LegalPersonReviewRequest Model { get; }
}

internal abstract class LegalPersonReviewCommandHandler(ISabteAsnadVaAmlakService service)
{
    protected Task<Result<LegalPersonReviewResult>> ExecuteAsync(
        LegalPersonReviewOperation operation,
        LegalPersonReviewRequest model,
        CancellationToken cancellationToken) =>
        service.SendItemsInfoForLegalPersonReviewAsync(operation, model, cancellationToken);
}

internal abstract class LegalPersonReviewCommandValidator<TCommand> : AbstractValidator<TCommand>
    where TCommand : ILegalPersonReviewCommand
{
    protected LegalPersonReviewCommandValidator()
    {
        RuleFor(x => x.Model)
            .NotNull()
            .WithMessage("اطلاعات درخواست را وارد کنید.");

        RuleFor(x => x.Model.NationalCode)
            .NotEmpty()
            .WithMessage("شناسه ملی شخصیت حقوقی را وارد کنید.")
            .When(x => x.Model is not null);

        RuleFor(x => x.Model.UniqueRequestId)
            .NotEmpty()
            .WithMessage("شناسه یکتای درخواست را وارد کنید.")
            .When(x => x.Model is not null);
    }
}
