using Kama.Application.Caching;
using Kama.Domain;
using Kama.ExternalService.Module.SabtAhval.Shared;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryCompany.Shared;

internal sealed class FakeSabtAsnadService(
    IOptionsMonitor<SabtAhvalOptions> optionsMonitor,
    ICacheService cacheService) : ICompanyInformationService
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            return File.Exists(optionsMonitor.CurrentValue.FakeCompanyDataPath)
                ? Task.FromResult(HealthCheckResult.Healthy())
                : Task.FromResult(HealthCheckResult.Unhealthy());
        }
        catch (Exception ex)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy(exception: ex));
        }
    }

    public async Task<Result<CompanyInformation>> GetInformationAsync(string nationalCode, CancellationToken cancellationToken)
    {
        List<CompanyInformation> cached = await cacheService.GetAsync<List<CompanyInformation>>("companyInformations", cancellationToken) ?? [];

        if (cached.Count == 0)
        {
            string jsonContent = await File.ReadAllTextAsync(optionsMonitor.CurrentValue.FakeCompanyDataPath, cancellationToken);
            cached = JsonConvert.DeserializeObject<List<CompanyInformation>>(jsonContent)!;
            await cacheService.SetAsync("companyInformations", cached, TimeSpan.FromHours(24), cancellationToken);
        }

        CompanyInformation? companyInfo = cached.Find(c => c.NationalCode == nationalCode);

        if (companyInfo is null)
        {
            return Result.Failure<CompanyInformation>(Error.InquiryError("-1", "اطلاعات واحد حقوقی یافت نشد."));
        }

        return Result.Success(companyInfo);
    }
}
