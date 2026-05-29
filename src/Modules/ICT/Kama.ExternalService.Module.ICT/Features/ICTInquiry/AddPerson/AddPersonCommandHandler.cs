using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.ICT.Features.ICTInquiry.Shared;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.AddPerson;

internal sealed class AddPersonCommandHandler(IIctService ictService)
    : ICommandHandler<AddPersonCommand, IctAddPersonResult>
{
    public Task<Result<IctAddPersonResult>> Handle(AddPersonCommand request, CancellationToken cancellationToken)
        => ictService.AddPersonAsync(new IctAddPerson
        {
            Id = request.Id,
            FirstName = request.FirstName,
            LastName = request.LastName,
            NationalCode = request.NationalCode,
            Code = request.Code,
            OrganName = request.OrganName,
            OrganCode = request.OrganCode,
            PostTitle = request.PostTitle,
        }, cancellationToken);
}
