using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.Sms.Features.SendSms.ByChaparProvider.Shared;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByChaparProvider.SendSingleMessage;

internal sealed class SendSmsByChaparCommandHandler(IChaparService chaparService) : ICommandHandler<SendSmsByChaparCommand>
{
    public async Task<Result> Handle(SendSmsByChaparCommand request, CancellationToken cancellationToken)
    {
        return await chaparService.SendAsync(
            nationalCode: request.NationalCode,
            requestType: request.RequestType,
            message: request.Message,
            cancellationToken: cancellationToken);
    }
}
