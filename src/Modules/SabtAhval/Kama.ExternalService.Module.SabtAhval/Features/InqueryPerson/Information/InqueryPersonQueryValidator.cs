using FluentValidation;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryPerson.Information;

internal sealed class InqueryPersonQueryValidator : AbstractValidator<InqueryPersonQuery>
{
    public InqueryPersonQueryValidator()
    {
        RuleFor(x => x.BirthDate)
            .NotEmpty()
            .WithMessage("تاریخ تولد را وارد کنید.");

        RuleFor(x => x.NationalCode)
            .NotEmpty()
            .WithMessage("کدملی را وارد کنید.");
    }
}
