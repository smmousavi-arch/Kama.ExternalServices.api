using FluentValidation;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.GetParticipateDailyFromGateway;

internal sealed class GetParticipateDailyFromGatewayQueryValidator : AbstractValidator<GetParticipateDailyFromGatewayQuery>
{
    public GetParticipateDailyFromGatewayQueryValidator()
    {
        RuleFor(x => x.Date)
            .NotEmpty();
    }
}
