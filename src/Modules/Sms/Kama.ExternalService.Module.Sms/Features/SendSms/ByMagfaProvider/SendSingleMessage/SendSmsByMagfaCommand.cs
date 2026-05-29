using Kama.Application.Messaging;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByMagfaProvider.SendSingleMessage;

internal sealed record SendSmsByMagfaCommand(string CellPhone, string Message) : ICommand;
