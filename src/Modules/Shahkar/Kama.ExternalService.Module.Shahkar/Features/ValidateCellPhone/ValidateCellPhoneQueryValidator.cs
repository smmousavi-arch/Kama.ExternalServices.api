using FluentValidation;

namespace Kama.ExternalService.Module.Shahkar.Features.ValidateCellPhone;

internal sealed class ValidateCellPhoneQueryValidator : AbstractValidator<ValidateCellPhoneQuery>
{
    public ValidateCellPhoneQueryValidator()
    {
        RuleFor(x => x.CellPhone)
            .NotEmpty()
            .WithMessage("شماره موبایل را وارد کنید");

        RuleFor(x => x.NationalCode)
            .NotEmpty()
            .WithMessage("کدملی را وارد کنید.");
    }
}
