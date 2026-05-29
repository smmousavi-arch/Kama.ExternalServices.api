using System.Net;
using Flurl;
using Flurl.Http;
using Kama.Domain;
using Kama.ExternalService.Module.SabtAhval.Shared;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryAcademic.Shared;

internal sealed class AcademicInformationService(
    IOptionsMonitor<SabtAhvalOptions> optionsMonitor,
    ILogger<AcademicInformationService> logger) : IAcademicInformationService
{
    private const string ErrorMessage = "مشکلی در استعلام اطلاعات وجود دارد،لطفا با راهبر سامانه تماس بگیرید.";

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        const string path = "/Services/GSBEstelamMadrakTahsili";

        try
        {
            IFlurlResponse response = await optionsMonitor.CurrentValue.Host
                .AppendPathSegment(path)
                .WithBasicAuth(optionsMonitor.CurrentValue.Username, optionsMonitor.CurrentValue.Password)
                .PostJsonAsync(new { NationalCode = string.Empty, Name = string.Empty }, cancellationToken: cancellationToken);

            return response.StatusCode == 200
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy();
        }
        catch (Exception)
        {
            return HealthCheckResult.Unhealthy();
        }
    }

    public async Task<Result<AcademicInformation>> GetInformationAsync(
        string nationalCode,
        string msrtTrackingCode,
        CancellationToken cancellationToken)
    {
        const string path = "/Services/GSBEstelamMadrakTahsili";

        try
        {
            var payload = new
            {
                parameters = new[]
                {
                    new { parameterName = "nationalCode", parameterValue = nationalCode },
                    new { parameterName = "trackCode", parameterValue = msrtTrackingCode }
                }
            };

            IFlurlResponse response = await optionsMonitor.CurrentValue.Host
                .AppendPathSegment(path)
                .WithBasicAuth(optionsMonitor.CurrentValue.Username, optionsMonitor.CurrentValue.Password)
                .PostJsonAsync(payload, cancellationToken: cancellationToken);

            AcademicInformationResponse? result = await response.GetJsonAsync<AcademicInformationResponse>();

            if (result is null)
            {
                logger.LogError("error in AcademicInformationService: {Message}", "response is null");
                return Result.Failure<AcademicInformation>(new Error("-1", ErrorMessage, ErrorType.InquiryError));
            }

            if (result.Status.StatusCode != (int)HttpStatusCode.OK)
            {
                logger.LogError("error in AcademicInformationService: {Status}", result.Status.Message);
                return Result.Failure<AcademicInformation>(new Error("-1", ErrorMessage, ErrorType.InquiryError));
            }

            if (result.Result.Status.StatusCode != (int)HttpStatusCode.OK)
            {
                logger.LogError("Error in AcademicInformationService: {Message}", result.Result.Status.Message);
                return Result.Failure<AcademicInformation>(new Error(result.Result.Status.StatusCode.ToString(), ErrorMessage, ErrorType.InquiryError));
            }

            if (result.Result.Data == null || !result.Result.Data.Any())
            {
                if (logger.IsEnabled(LogLevel.Information))
                {
                    logger.LogInformation("No academic records found for national code: {NationalCode}", nationalCode);
                }
                return Result.Failure<AcademicInformation>(new Error("404", "هیچ رکورد تحصیلی یافت نشد", ErrorType.NotFound));
            }

            return Result.Success(result.ToAcademicInformation());
        }
        catch (FlurlHttpException ex)
        {
            string code = (ex.StatusCode is null ? (int)HttpStatusCode.NoContent : ex.StatusCode!).ToString();
            logger.LogError(ex, nameof(AcademicInformationService));
            return Result.Failure<AcademicInformation>(new Error(code!, ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(AcademicInformationService));
            return Result.Failure<AcademicInformation>(new Error("-1", ErrorMessage, ErrorType.Failure));
        }
    }
}
