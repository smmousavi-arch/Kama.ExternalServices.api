using FluentValidation;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.GetAccuratePosition;

internal sealed class GetAccuratePositionQueryValidator : AbstractValidator<GetAccuratePositionQuery>
{
    public GetAccuratePositionQueryValidator()
    {
        RuleFor(x => x.PostalCode)
            .NotEmpty()
            .WithMessage("کد پستی را وارد کنید.");
    }
}
