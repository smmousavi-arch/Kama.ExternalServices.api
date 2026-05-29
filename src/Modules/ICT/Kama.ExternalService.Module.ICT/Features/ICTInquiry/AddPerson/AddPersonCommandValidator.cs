using FluentValidation;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.AddPerson;

internal sealed class AddPersonCommandValidator : AbstractValidator<AddPersonCommand>
{
    public AddPersonCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.NationalCode)
            .NotEmpty()
            .Length(10);

        RuleFor(x => x.OrganName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.OrganCode)
            .NotEmpty()
            .MaximumLength(50);
    }
}
