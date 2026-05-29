using FluentValidation;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByTalirkouProvider.SendSingleMessage;

internal sealed class SendSmsByTalirkouCommandValidator : AbstractValidator<SendSmsByTalirkouCommand>
{
    public SendSmsByTalirkouCommandValidator()
    {
        RuleFor(x => x.Message)
            .NotEmpty()
            .WithMessage("متن پیام را وارد کنید");

        RuleFor(x => x.CellPhone)
            .NotEmpty()
            .WithMessage("شماره موبایل را وارد کنید")
            .Matches(@"^(\+?98|0)?9\d{9}$")
            .WithMessage("شماره موبایل وارد شده معتبر نیست");
    }
}
