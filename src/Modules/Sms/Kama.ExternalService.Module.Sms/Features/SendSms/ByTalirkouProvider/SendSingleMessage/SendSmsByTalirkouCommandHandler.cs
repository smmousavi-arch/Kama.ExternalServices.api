using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.Sms.Features.SendSms.ByTalirkouProvider.Shared;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByTalirkouProvider.SendSingleMessage;

internal sealed class SendSmsByTalirkouCommandHandler(ITalirkouService talirkouService) : ICommandHandler<SendSmsByTalirkouCommand>
{
    public async Task<Result> Handle(SendSmsByTalirkouCommand request, CancellationToken cancellationToken)
    {
        return await talirkouService.SendAsync(
            cellPhones: [request.CellPhone],
            messages: [request.Message],
            cancellationToken: cancellationToken);
    }
}
