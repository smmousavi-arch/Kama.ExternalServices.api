using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.ICT.Features.ICTInquiry.Shared;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.EditPerson;

internal sealed class EditPersonCommandHandler(IIctService ictService)
    : ICommandHandler<EditPersonCommand, IctAddPersonResult>
{
    public Task<Result<IctAddPersonResult>> Handle(EditPersonCommand request, CancellationToken cancellationToken)
        => ictService.EditPersonAsync(request.Code, new IctEditPerson
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            PostTitle = request.PostTitle,
        }, cancellationToken);
}
