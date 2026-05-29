using Kama.Application.Caching;
using Kama.Domain;
using Kama.ExternalService.Module.SabtAhval.Shared;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryAcademic.Shared;

internal sealed class FakeAcademicInformationService(
    IOptionsMonitor<SabtAhvalOptions> optionsMonitor,
    ICacheService cacheService) : IAcademicInformationService
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            return File.Exists(optionsMonitor.CurrentValue.FakeAcademicDataPath)
                ? Task.FromResult(HealthCheckResult.Healthy())
                : Task.FromResult(HealthCheckResult.Unhealthy());
        }
        catch (Exception ex)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy(exception: ex));
        }
    }

    public async Task<Result<AcademicInformation>> GetInformationAsync(
        string nationalCode,
        string msrtTrackingCode,
        CancellationToken cancellationToken)
    {
        List<AcademicInformationResponse> cached = await cacheService.GetAsync<List<AcademicInformationResponse>>("academicInformations", cancellationToken) ?? [];

        if (cached.Count == 0)
        {
            string jsonContent = await File.ReadAllTextAsync(optionsMonitor.CurrentValue.FakeAcademicDataPath, cancellationToken);
            cached = JsonConvert.DeserializeObject<List<AcademicInformationResponse>>(jsonContent)!;
            await cacheService.SetAsync("academicInformations", cached, TimeSpan.FromHours(24), cancellationToken);
        }

        var academicInfo = cached
            .Find(d => d.Result.Data.FirstOrDefault()?.PersonInfo.NationalCode == nationalCode)
            ?.ToAcademicInformation();

        if (academicInfo is null)
        {
            return Result.Failure<AcademicInformation>(Error.InquiryError("-1", "سوابق تحصیلی یافت نشد."));
        }

        return Result.Success(academicInfo);
    }
}
