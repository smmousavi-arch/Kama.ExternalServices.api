using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.SabtAhval.Features.PersonInquiry.Shared;

namespace Kama.ExternalService.Module.SabtAhval.Features.PersonInquiry.PersonImage;

internal sealed class GetPersonImageQueryHandler(ISabteAhvalService personInformationService)
    : IQueryHandler<GetPersonImageQuery, byte[]>
{
    public async Task<Result<byte[]>> Handle(GetPersonImageQuery request, CancellationToken cancellationToken)
    {
        return await personInformationService.GetImageAsync(request.NationalCode, request.SerialNumber, cancellationToken);
    }
}
