using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.SabtAhval.Features.PersonInquiry.Shared;

namespace Kama.ExternalService.Module.SabtAhval.Features.PersonInquiry.Information;

internal sealed class PersonInquiryQueryHandler(ISabteAhvalService personInformationService)
    : IQueryHandler<PersonInquiryQuery, PersonInformation>
{
    public async Task<Result<PersonInformation>> Handle(PersonInquiryQuery request, CancellationToken cancellationToken)
    {
        return await personInformationService.GetInformationAsync(request.NationalCode, request.BirthDate, cancellationToken);
    }
}
