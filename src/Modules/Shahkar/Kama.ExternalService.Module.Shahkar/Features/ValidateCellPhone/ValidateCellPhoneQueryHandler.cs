using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.Shahkar.Features.ValidateCellPhone.Shared;

namespace Kama.ExternalService.Module.Shahkar.Features.ValidateCellPhone;

internal sealed class ValidateCellPhoneQueryHandler(IShahkarService shahkarService) : IQueryHandler<ValidateCellPhoneQuery>
{
    public async Task<Result> Handle(ValidateCellPhoneQuery request, CancellationToken cancellationToken)
    {
        return await shahkarService.ValidateAsync(request.NationalCode, request.CellPhone, cancellationToken);
    }
}
