using FluentValidation;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryAcademic;

internal sealed class AcademicInformationQueryValidator : AbstractValidator<AcademicInformationQuery>
{
    public AcademicInformationQueryValidator()
    {
        RuleFor(x => x.NationalCode)
            .NotEmpty()
            .WithMessage("کد ملی را وارد کنید.");

        RuleFor(x => x.TrackingCode)
            .NotEmpty()
            .WithMessage("کدرهگیری را وارد کنید.");
    }
}
