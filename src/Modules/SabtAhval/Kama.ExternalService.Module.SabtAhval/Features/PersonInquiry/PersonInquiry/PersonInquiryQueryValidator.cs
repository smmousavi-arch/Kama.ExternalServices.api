using FluentValidation;

namespace Kama.ExternalService.Module.SabtAhval.Features.PersonInquiry.Information;

internal sealed class PersonInquiryQueryValidator : AbstractValidator<PersonInquiryQuery>
{
    public PersonInquiryQueryValidator()
    {
        RuleFor(x => x.BirthDate)
            .NotEmpty()
            .WithMessage("تاریخ تولد را وارد کنید.");

        RuleFor(x => x.NationalCode)
            .NotEmpty()
            .WithMessage("کدملی را وارد کنید.");
    }
}
