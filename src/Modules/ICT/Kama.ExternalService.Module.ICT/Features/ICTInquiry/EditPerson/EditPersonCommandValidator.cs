using FluentValidation;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.EditPerson;

internal sealed class EditPersonCommandValidator : AbstractValidator<EditPersonCommand>
{
    public EditPersonCommandValidator()
    {
        RuleFor(x => x.Code)
            .GreaterThan(0);

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(100);
    }
}
