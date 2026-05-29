using FluentValidation;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.GetParticipateDaily;

internal sealed class GetParticipateDailyQueryValidator : AbstractValidator<GetParticipateDailyQuery>
{
    public GetParticipateDailyQueryValidator()
    {
        RuleFor(x => x.Date)
            .NotEmpty();
    }
}
