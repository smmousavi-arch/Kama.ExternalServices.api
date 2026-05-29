using Kama.Application.Caching;
using Kama.Domain;
using Kama.ExternalService.Module.PostalCode.Shared;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.Shared;

internal sealed class PostalCodeFakeService(
    IOptionsMonitor<PostalCodeOptions> optionsMonitor,
    ICacheService cacheService) : IPostalCodeService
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

    public async Task<Result<PostalCodeAddress>> GetAddressByPostalCodeAsync(
        string postalCode,
        CancellationToken cancellationToken)
    {
        List<FakePostalCodeRecord> cached = await cacheService.GetAsync<List<FakePostalCodeRecord>>("postalCodeAddresses", cancellationToken) ?? [];

        if (cached.Count == 0)
        {
            string jsonContent = await File.ReadAllTextAsync(optionsMonitor.CurrentValue.FakeDataPath, cancellationToken);
            cached = JsonConvert.DeserializeObject<List<FakePostalCodeRecord>>(jsonContent)!;
            await cacheService.SetAsync("postalCodeAddresses", cached, TimeSpan.FromHours(24), cancellationToken);
        }

        FakePostalCodeRecord? record = cached.Find(r => r.PostalCode == postalCode);

        if (record is null)
        {
            return Result.Failure<PostalCodeAddress>(Error.InquiryError("-1", "آدرس کد پستی مورد نظر یافت نشد."));
        }

        return Result.Success(new PostalCodeAddress
        {
            PostalCode = postalCode,
            ProvinceName = record.ProvinceName,
            CityName = record.CityName,
            TownName = record.TownName,
            DistrictName = record.DistrictName,
            LocalityName = record.LocalityName,
            VillageName = record.VillageName,
            SubLocality = record.SubLocality,
            Street = record.Street,
            Street2 = record.Street2,
            HouseNumber = record.HouseNumber,
            BuildingName = record.BuildingName,
            Description = record.Description,
            Floor = record.Floor,
            SideFloor = record.SideFloor,
            LocationName = record.LocationName,
            Lat = record.Lat,
            Lon = record.Lon
        });
    }

    public async Task<Result<PostalCodePosition>> GetAccuratePositionAsync(
        string postalCode,
        CancellationToken cancellationToken)
    {
        List<FakePostalCodeRecord> cached = await cacheService.GetAsync<List<FakePostalCodeRecord>>("postalCodeAddresses", cancellationToken) ?? [];

        if (cached.Count == 0)
        {
            string jsonContent = await File.ReadAllTextAsync(optionsMonitor.CurrentValue.FakeDataPath, cancellationToken);
            cached = JsonConvert.DeserializeObject<List<FakePostalCodeRecord>>(jsonContent)!;
            await cacheService.SetAsync("postalCodeAddresses", cached, TimeSpan.FromHours(24), cancellationToken);
        }

        FakePostalCodeRecord? record = cached.Find(r => r.PostalCode == postalCode);

        if (record is null)
        {
            return Result.Failure<PostalCodePosition>(Error.InquiryError("-1", "موقعیت کد پستی مورد نظر یافت نشد."));
        }

        return Result.Success(new PostalCodePosition(postalCode, record.Lat, record.Lon));
    }

    public async Task<Result<PostalCodeAddressString>> GetAddressStringByPostCodeAsync(
        string postalCode,
        CancellationToken cancellationToken)
    {
        List<FakePostalCodeRecord> cached = await cacheService.GetAsync<List<FakePostalCodeRecord>>("postalCodeAddresses", cancellationToken) ?? [];

        if (cached.Count == 0)
        {
            string jsonContent = await File.ReadAllTextAsync(optionsMonitor.CurrentValue.FakeDataPath, cancellationToken);
            cached = JsonConvert.DeserializeObject<List<FakePostalCodeRecord>>(jsonContent)!;
            await cacheService.SetAsync("postalCodeAddresses", cached, TimeSpan.FromHours(24), cancellationToken);
        }

        FakePostalCodeRecord? record = cached.Find(r => r.PostalCode == postalCode);

        if (record is null)
        {
            return Result.Failure<PostalCodeAddressString>(Error.InquiryError("-1", "آدرس کد پستی مورد نظر یافت نشد."));
        }

        return Result.Success(new PostalCodeAddressString(postalCode, record.LocationName));
    }

    public async Task<Result<IReadOnlyList<PostalCodeValidationItem>>> ValidatePostalCodesAsync(
        IEnumerable<string> postalCodes,
        CancellationToken cancellationToken)
    {
        List<FakePostalCodeRecord> cached = await cacheService.GetAsync<List<FakePostalCodeRecord>>("postalCodeAddresses", cancellationToken) ?? [];

        if (cached.Count == 0)
        {
            string jsonContent = await File.ReadAllTextAsync(optionsMonitor.CurrentValue.FakeDataPath, cancellationToken);
            cached = JsonConvert.DeserializeObject<List<FakePostalCodeRecord>>(jsonContent)!;
            await cacheService.SetAsync("postalCodeAddresses", cached, TimeSpan.FromHours(24), cancellationToken);
        }

        IReadOnlyList<PostalCodeValidationItem> result = postalCodes
            .Select(p => new PostalCodeValidationItem(p, cached.Exists(r => r.PostalCode == p)))
            .ToList();

        return Result.Success(result);
    }

    private sealed class FakePostalCodeRecord
    {
        public string PostalCode { get; set; }
        public string ProvinceName { get; set; }
        public string CityName { get; set; }
        public string TownName { get; set; }
        public string DistrictName { get; set; }
        public string LocalityName { get; set; }
        public string VillageName { get; set; }
        public string SubLocality { get; set; }
        public string Street { get; set; }
        public string Street2 { get; set; }
        public string HouseNumber { get; set; }
        public string BuildingName { get; set; }
        public string Description { get; set; }
        public string Floor { get; set; }
        public string SideFloor { get; set; }
        public string LocationName { get; set; }
        public float Lat { get; set; }
        public float Lon { get; set; }
    }
}
