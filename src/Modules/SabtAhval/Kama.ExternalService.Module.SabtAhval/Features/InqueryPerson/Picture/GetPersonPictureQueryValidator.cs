using FluentValidation;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryPerson.Picture;

internal sealed class GetPersonPictureQueryValidator : AbstractValidator<GetPersonPictureQuery>
{
    public GetPersonPictureQueryValidator()
    {
        RuleFor(x => x.SerialNumber)
            .NotEmpty()
            .WithMessage("شماره سریال کارت ملی را وارد کنید.");

        RuleFor(x => x.NationalCode)
            .NotEmpty()
            .WithMessage("کدملی را وارد کنید.");
    }
}
