using FluentValidation;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryCompany;

internal sealed class CompanyInformationQueryValidator : AbstractValidator<CompanyInformationQuery>
{
    public CompanyInformationQueryValidator()
    {
        RuleFor(x => x.NationalCode)
            .NotEmpty()
            .WithMessage("شناسه ملی را وارد کنید.");
    }
}
