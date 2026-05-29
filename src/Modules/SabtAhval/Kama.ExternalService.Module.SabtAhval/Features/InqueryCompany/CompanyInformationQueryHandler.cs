using Kama.Application.Messaging;
using Kama.Domain;
using Kama.ExternalService.Module.SabtAhval.Features.InqueryCompany.Shared;
using Microsoft.Extensions.Logging;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryCompany;

internal sealed class CompanyInformationQueryHandler(
    ILogger<CompanyInformationQueryHandler> logger,
    ICompanyInformationService companyInformationService) : IQueryHandler<CompanyInformationQuery, CompanyInformation>
{
    public async Task<Result<CompanyInformation>> Handle(CompanyInformationQuery request, CancellationToken cancellationToken)
    {
        try
        {
            return await companyInformationService.GetInformationAsync(request.NationalCode, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(CompanyInformationQueryHandler));
            return Result.Failure<CompanyInformation>(Error.Problem("-1", "مشکلی در استعلام شناسه ملی وجود دارد."));
        }
    }
}
