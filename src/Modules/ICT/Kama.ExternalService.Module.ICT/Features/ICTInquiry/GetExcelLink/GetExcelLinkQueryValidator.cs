using FluentValidation;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.GetExcelLink;

internal sealed class GetExcelLinkQueryValidator : AbstractValidator<GetExcelLinkQuery>
{
    public GetExcelLinkQueryValidator()
    {
        RuleFor(x => x.Date)
            .NotEmpty();
    }
}
