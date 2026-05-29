using FluentValidation;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.GetAddressStringByPostCode;

internal sealed class GetAddressStringByPostCodeQueryValidator : AbstractValidator<GetAddressStringByPostCodeQuery>
{
    public GetAddressStringByPostCodeQueryValidator()
    {
        RuleFor(x => x.PostalCode)
            .NotEmpty()
            .WithMessage("کد پستی را وارد کنید.");
    }
}
