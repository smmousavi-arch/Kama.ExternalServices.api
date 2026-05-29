using FluentValidation;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.ValidatePostalCodes;

internal sealed class ValidatePostalCodesQueryValidator : AbstractValidator<ValidatePostalCodesQuery>
{
    public ValidatePostalCodesQueryValidator()
    {
        RuleFor(x => x.PostalCodes)
            .NotEmpty()
            .WithMessage("لیست کد پستی را وارد کنید.");
    }
}
