using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.Shared;

internal interface IIctService : IHealthCheck
{
    Task<Result<IctExcelLink>> GetExcelLinkAsync(DateOnly date, CancellationToken cancellationToken);

    Task<Result<IReadOnlyList<IctParticipateDaily>>> GetParticipateDailyAsync(DateOnly date, CancellationToken cancellationToken);

    Task<Result<IReadOnlyList<IctParticipateDaily>>> GetParticipateDailyFromGatewayAsync(DateOnly date, CancellationToken cancellationToken);

    Task<Result<IctAddPersonResult>> AddPersonAsync(IctAddPerson person, CancellationToken cancellationToken);

    Task<Result<IctAddPersonResult>> EditPersonAsync(long code, IctEditPerson person, CancellationToken cancellationToken);

    Task<Result> DeletePersonAsync(string code, CancellationToken cancellationToken);
}
