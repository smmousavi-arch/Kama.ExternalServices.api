using Kama.Application.Messaging;
using Kama.ExternalService.Module.Sms.Features.SendSms.ByChaparProvider.Shared;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByChaparProvider.SendSingleMessage;

internal sealed record SendSmsByChaparCommand(
    string NationalCode,
    ChaparRequestType RequestType,
    string Message) : ICommand;
