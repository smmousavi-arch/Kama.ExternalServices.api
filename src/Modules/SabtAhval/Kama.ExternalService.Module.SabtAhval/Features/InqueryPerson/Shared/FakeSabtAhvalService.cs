using Kama.Application.Caching;
using Kama.Domain;
using Kama.ExternalService.Module.SabtAhval.Shared;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryPerson.Shared;

internal sealed class FakeSabtAhvalService(
    IOptionsMonitor<SabtAhvalOptions> optionsMonitor,
    ILogger<FakeSabtAhvalService> logger,
    ICacheService cacheService) : IPersonInformationService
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

    public async Task<Result<PersonInformation>> GetInformationAsync(
        string nationalCode,
        DateOnly birthDate,
        CancellationToken cancellationToken)
    {
        List<FakePersonRecord> cached = await cacheService.GetAsync<List<FakePersonRecord>>("personInformations", cancellationToken) ?? [];

        if (cached.Count == 0)
        {
            string jsonContent = await File.ReadAllTextAsync(optionsMonitor.CurrentValue.FakeDataPath, cancellationToken);
            cached = JsonConvert.DeserializeObject<List<FakePersonRecord>>(jsonContent)!;
            await cacheService.SetAsync("personInformations", cached, TimeSpan.FromHours(24), cancellationToken);
        }

        FakePersonRecord? personInfo = cached.Find(p => p.NationalCode == nationalCode);

        if (personInfo is null)
        {
            return Result.Failure<PersonInformation>(Error.InquiryError("-1", "اطلاعات فرد یافت نشد."));
        }

        return Result.Success(new PersonInformation
        {
            NationalCode = nationalCode,
            BCNumber = personInfo.BCNumber,
            BirthDateJalali = personInfo.BirthDateJalali,
            FatherName = personInfo.FatherName,
            FirstName = personInfo.FirstName,
            LastName = personInfo.LastName,
            Gender = personInfo.Gender,
            IsDead = personInfo.IsDead
        });
    }

    public async Task<Result<byte[]>> GetPictureAsync(
        string nationalCode,
        string serialNumber,
        CancellationToken cancellationToken)
    {
        byte[] personImage = await cacheService.GetAsync<byte[]>($"personImage_{nationalCode}", cancellationToken) ?? [];

        if (personImage.Length <= 1)
        {
            string imagePath = $"{optionsMonitor.CurrentValue.FakeImagePersonPath}/{nationalCode}.jpeg";

            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Image path : {ImagePath}", imagePath);
            }

            if (!File.Exists(imagePath))
            {
                return Result.Failure<byte[]>(Error.InquiryError("-1", "تصویر فرد مورد نظر یافت نشد"));
            }

            personImage = await File.ReadAllBytesAsync(imagePath, cancellationToken);
            await cacheService.SetAsync($"personImage_{nationalCode}", personImage, TimeSpan.FromHours(24), cancellationToken);
        }

        return personImage;
    }

    private sealed class FakePersonRecord
    {
        public string NationalCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public string BCNumber { get; set; }
        public int Gender { get; set; }
        public bool IsDead { get; set; }
        public string BirthDateJalali { get; set; }
    }
}
