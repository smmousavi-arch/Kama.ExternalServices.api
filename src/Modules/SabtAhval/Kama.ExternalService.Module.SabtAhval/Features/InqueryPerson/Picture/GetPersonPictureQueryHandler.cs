using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.SabtAhval.Features.InqueryPerson.Shared;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryPerson.Picture;

internal sealed class GetPersonPictureQueryHandler(IPersonInformationService personInformationService)
    : IQueryHandler<GetPersonPictureQuery, byte[]>
{
    public async Task<Result<byte[]>> Handle(GetPersonPictureQuery request, CancellationToken cancellationToken)
    {
        return await personInformationService.GetPictureAsync(request.NationalCode, request.SerialNumber, cancellationToken);
    }
}
