using FluentValidation;

namespace Kama.ExternalService.Module.BonyadShahid.Features.Inquiry.GetInquiry;

internal sealed class GetInquiryQueryValidator : AbstractValidator<GetInquiryQuery>
{
    public GetInquiryQueryValidator()
    {
        RuleFor(x => x.NationalCode)
            .NotEmpty()
            .WithMessage("کدملی را وارد کنید.");
    }
}
