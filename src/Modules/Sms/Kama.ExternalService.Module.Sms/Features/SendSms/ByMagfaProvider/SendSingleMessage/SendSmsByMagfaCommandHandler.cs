using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.Sms.Features.SendSms.ByMagfaProvider.Shared;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByMagfaProvider.SendSingleMessage;

internal sealed class SendSmsByMagfaCommandHandler(IMagfaService magfaService) : ICommandHandler<SendSmsByMagfaCommand>
{
    public async Task<Result> Handle(SendSmsByMagfaCommand request, CancellationToken cancellationToken)
    {
        return await magfaService.SendAsync(
            cellPhones: [request.CellPhone],
            messages: [request.Message],
            cancellationToken: cancellationToken);
    }
}

