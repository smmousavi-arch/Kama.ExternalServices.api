using FluentValidation;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByMagfaProvider.SendSingleMessage;

internal sealed class SendSmsByMagfaCommandValidator : AbstractValidator<SendSmsByMagfaCommand>
{
    public SendSmsByMagfaCommandValidator()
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

