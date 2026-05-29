using Kama.Application.Caching;
using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Module.Shahkar.Features.ValidateCellPhone.Shared;

internal sealed class FakeShahkarService(
    IOptionsMonitor<ShahkarOptions> optionsMonitor,
    ICacheService cacheService) : IShahkarService
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            return File.Exists(optionsMonitor.CurrentValue.FakeDataPath)
                ? Task.FromResult(HealthCheckResult.Healthy())
                : Task.FromResult(HealthCheckResult.Unhealthy());
        }
        catch (Exception ex)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy(exception: ex));
        }
    }

    public async Task<Result> ValidateAsync(string nationalCode, string cellPhone, CancellationToken cancellationToken)
    {
        List<FakeShahkarRecord> cached = await cacheService.GetAsync<List<FakeShahkarRecord>>("ShahkarResponse", cancellationToken) ?? [];

        if (cached.Count == 0)
        {
            string jsonContent = await File.ReadAllTextAsync(optionsMonitor.CurrentValue.FakeDataPath, cancellationToken);
            cached = Newtonsoft.Json.JsonConvert.DeserializeObject<List<FakeShahkarRecord>>(jsonContent)!;
            await cacheService.SetAsync("ShahkarResponse", cached, TimeSpan.FromHours(24), cancellationToken);
        }

        FakeShahkarRecord? record = cached.Find(r => r.NationalCode == nationalCode && r.PhoneNumber == cellPhone);

        if (record is null)
        {
            return Result.Failure(Error.InquiryError("-1", "فرد مورد نظر یافت نشد"));
        }

        if (!record.Result)
        {
            return Result.Failure(Error.InquiryError("-1", "شماره موبایل مورد تایید نیست"));
        }

        return Result.Success();
    }

    private sealed class FakeShahkarRecord
    {
        public string NationalCode { get; set; }
        public string PhoneNumber { get; set; }
        public bool Result { get; set; }
    }
}
