using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.ICT.Features.ICTInquiry.Shared;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.DeletePerson;

internal sealed class DeletePersonCommandHandler(IIctService ictService)
    : ICommandHandler<DeletePersonCommand>
{
    public Task<Result> Handle(DeletePersonCommand request, CancellationToken cancellationToken)
        => ictService.DeletePersonAsync(request.Code, cancellationToken);
}
