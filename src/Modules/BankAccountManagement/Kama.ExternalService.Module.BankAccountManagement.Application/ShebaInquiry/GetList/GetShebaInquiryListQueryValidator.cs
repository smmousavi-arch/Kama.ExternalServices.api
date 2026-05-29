using FluentValidation;

namespace Kama.ExternalService.Module.BankAccountManagement.Application.ShebaInquiry.GetList;

internal sealed class GetShebaInquiryListQueryValidator : AbstractValidator<GetShebaInquiryListQuery>
{
    public GetShebaInquiryListQueryValidator()
    {
        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("لیست استعلام خالی است")
            .Must(items => items.Count <= 200)
            .WithMessage("حداکثر 200 مورد در هر درخواست مجاز است");
    }
}
