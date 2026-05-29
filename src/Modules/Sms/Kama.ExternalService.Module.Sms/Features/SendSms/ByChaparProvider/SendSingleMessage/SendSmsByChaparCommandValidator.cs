using FluentValidation;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByChaparProvider.SendSingleMessage;

internal sealed class SendSmsByChaparCommandValidator : AbstractValidator<SendSmsByChaparCommand>
{
    public SendSmsByChaparCommandValidator()
    {
        RuleFor(x => x.Message)
            .NotEmpty()
            .WithMessage("متن پیام را وارد کنید");

        RuleFor(x => x.NationalCode)
            .NotEmpty()
            .WithMessage("کد ملی را وارد کنید");
    }
}
