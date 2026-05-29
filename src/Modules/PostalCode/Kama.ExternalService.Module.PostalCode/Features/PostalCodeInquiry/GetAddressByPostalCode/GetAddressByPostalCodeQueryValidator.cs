using FluentValidation;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.GetAddressByPostalCode;

internal sealed class GetAddressByPostalCodeQueryValidator : AbstractValidator<GetAddressByPostalCodeQuery>
{
    public GetAddressByPostalCodeQueryValidator()
    {
        RuleFor(x => x.PostalCode)
            .NotEmpty()
            .WithMessage("کد پستی را وارد کنید.");
    }
}
