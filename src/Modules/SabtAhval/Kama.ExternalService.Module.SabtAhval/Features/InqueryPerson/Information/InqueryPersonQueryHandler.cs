using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.SabtAhval.Features.InqueryPerson.Shared;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryPerson.Information;

internal sealed class InqueryPersonQueryHandler(IPersonInformationService personInformationService)
    : IQueryHandler<InqueryPersonQuery, PersonInformation>
{
    public async Task<Result<PersonInformation>> Handle(InqueryPersonQuery request, CancellationToken cancellationToken)
    {
        return await personInformationService.GetInformationAsync(request.NationalCode, request.BirthDate, cancellationToken);
    }
}
