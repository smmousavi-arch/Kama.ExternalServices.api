using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.SabtAhval.Features.InqueryAcademic.Shared;
using Microsoft.Extensions.Logging;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryAcademic;

internal sealed class AcademicInformationQueryHandler(
    ILogger<AcademicInformationQueryHandler> logger,
    IAcademicInformationService academicInformationService) : IQueryHandler<AcademicInformationQuery, AcademicInformation>
{
    public async Task<Result<AcademicInformation>> Handle(AcademicInformationQuery request, CancellationToken cancellationToken)
    {
        try
        {
            return await academicInformationService.GetInformationAsync(request.NationalCode, request.TrackingCode, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(AcademicInformationQueryHandler));
            return Result.Failure<AcademicInformation>(Error.Problem("-1", $"مشکلی در استعلام سوابق تحصیلی وجود دارد . {ex.Message}"));
        }
    }
}
