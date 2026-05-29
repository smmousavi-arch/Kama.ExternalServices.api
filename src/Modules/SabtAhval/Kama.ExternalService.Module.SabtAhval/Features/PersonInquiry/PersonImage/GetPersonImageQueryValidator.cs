using FluentValidation;

namespace Kama.ExternalService.Module.SabtAhval.Features.PersonInquiry.PersonImage;

internal sealed class GetPersonImageQueryValidator : AbstractValidator<GetPersonImageQuery>
{
    public GetPersonImageQueryValidator()
    {
        RuleFor(x => x.SerialNumber)
            .NotEmpty()
            .WithMessage("شماره سریال کارت ملی را وارد کنید.");

        RuleFor(x => x.NationalCode)
            .NotEmpty()
            .WithMessage("کدملی را وارد کنید.");
    }
}
