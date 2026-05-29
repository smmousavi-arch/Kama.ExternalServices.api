using FluentValidation;

namespace Kama.ExternalService.Module.BankAccountManagement.Application.ShebaInquiry.Get;

internal sealed class GetShebaInquiryQueryValidator : AbstractValidator<GetShebaInquiryQuery>
{
    public GetShebaInquiryQueryValidator()
    {
        RuleFor(x => x.NationalCode)
            .NotEmpty()
            .WithMessage("کد ملی را وارد نمایید")
            .Matches(@"^\d{10}$")
            .WithMessage("کد ملی باید ۱۰ رقم باشد");

        RuleFor(x => x.ShebaId)
            .NotEmpty()
            .WithMessage("شماره شبا را وارد نمایید")
            .Matches(@"^IR\d{24}$")
            .WithMessage("فرمت شماره شبا صحیح نیست");
    }
}
