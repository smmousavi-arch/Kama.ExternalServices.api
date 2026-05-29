using FluentValidation;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.DeletePerson;

internal sealed class DeletePersonCommandValidator : AbstractValidator<DeletePersonCommand>
{
    public DeletePersonCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty();
    }
}
