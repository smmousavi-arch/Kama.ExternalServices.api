using FluentValidation;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.ValidatePostalCodeFormat;

internal sealed class ValidatePostalCodeFormatQueryValidator : AbstractValidator<ValidatePostalCodeFormatQuery>
{
    public ValidatePostalCodeFormatQueryValidator()
    {
        RuleFor(x => x.PostalCode)
            .NotEmpty()
            .WithMessage("کد پستی را وارد کنید.");
    }
}
