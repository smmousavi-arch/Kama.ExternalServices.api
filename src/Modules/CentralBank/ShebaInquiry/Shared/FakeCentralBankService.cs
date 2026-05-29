using System.Text.Json;
using System.Text.Json.Serialization;
using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Kama.ExternalService.Module.CentralBank.ShebaInquiry.Shared;

internal sealed class FakeCentralBankService(
    IHostEnvironment hostEnvironment,
    ILogger<FakeCentralBankService> logger) : ICentralBankService
{
    private const string FakeDataFileName = "Files/FakeData/CentralBank-Responses.json";
    private List<FakeShebaResponse>? _fakeResponses;

    public async Task<Result<ShebaInquiryResult>> CustomerHasShebaIdAsync(
        AccountOwnerType accountOwnerType,
        string nationalId,
        string? legalId,
        string shebaId,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Fake Central Bank Service: CustomerHasShebaId called with NationalId: {NationalId}, ShebaId: {ShebaId}",
            nationalId,
            shebaId);

        await LoadFakeDataAsync(cancellationToken);

        string identifier = accountOwnerType == AccountOwnerType.RealPerson ? nationalId : legalId ?? string.Empty;

        FakeShebaResponse? matchedResponse = _fakeResponses?.Find(r =>
            (r.NationalCode == identifier || r.LegalId == identifier) &&
            r.ShebaId == shebaId);

        bool isValid = matchedResponse?.Result ?? false;

        ShebaInquiryResult result = new()
        {
            IsValid = isValid,
            XTraceId = Guid.NewGuid().ToString(),
            StatusCode = 200,
            Message = isValid ? "Success (Fake)" : "Not matched (Fake)"
        };

        return Result.Success(result);
    }

    private async Task LoadFakeDataAsync(CancellationToken cancellationToken)
    {
        if (_fakeResponses is not null)
        {
            return;
        }

        string filePath = Path.Combine(hostEnvironment.ContentRootPath, FakeDataFileName);

        if (!File.Exists(filePath))
        {
            logger.LogWarning("Fake data file not found at {FilePath}", filePath);
            _fakeResponses = [];
            return;
        }

        string jsonContent = await File.ReadAllTextAsync(filePath, cancellationToken);
        _fakeResponses = JsonSerializer.Deserialize<List<FakeShebaResponse>>(jsonContent) ?? [];
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(HealthCheckResult.Healthy("Fake Central Bank Service is healthy"));
    }

    private sealed class FakeShebaResponse
    {
        [JsonPropertyName("NationalCode")]
        public string? NationalCode { get; set; }

        [JsonPropertyName("legalId")]
        public string? LegalId { get; set; }

        [JsonPropertyName("ShebaId")]
        public string? ShebaId { get; set; }

        [JsonPropertyName("Result")]
        public bool Result { get; set; }
    }
}
