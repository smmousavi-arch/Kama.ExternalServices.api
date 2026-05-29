using Kama.Application.Messaging;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByTalirkouProvider.SendSingleMessage;

internal sealed record SendSmsByTalirkouCommand(string CellPhone, string Message) : ICommand;
