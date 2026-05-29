using System.Net;
using Flurl;
using Flurl.Http;
using Kama.Domain;
using Kama.ExternalService.Module.SabtAhval.Shared;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryCompany.Shared;

internal sealed class SabtAsnadService(
    IOptionsMonitor<SabtAhvalOptions> optionsMonitor,
    ILogger<SabtAsnadService> logger) : ICompanyInformationService
{
    private const string ErrorMessage = "مشکلی در استعلام اطلاعات وجود دارد،لطفا با راهبر سامانه تماس بگیرید.";

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        const string path = "/Services/GSBCompanyGetLatestInfo";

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

    public async Task<Result<CompanyInformation>> GetInformationAsync(string nationalCode, CancellationToken cancellationToken)
    {
        const string path = "/Services/GSBCompanyGetLatestInfo";

        try
        {
            IFlurlResponse response = await optionsMonitor.CurrentValue.Host
                .AppendPathSegment(path)
                .WithBasicAuth(optionsMonitor.CurrentValue.Username, optionsMonitor.CurrentValue.Password)
                .PostJsonAsync(new { NationalCode = nationalCode, Name = string.Empty }, cancellationToken: cancellationToken);

            CompanyServiceResponse? result = await response.GetJsonAsync<CompanyServiceResponse>();

            if (result is null)
            {
                logger.LogError("error in SabtAsnadService: {Message}", "response is null");
                return Result.Failure<CompanyInformation>(new Error("-1", ErrorMessage, ErrorType.InquiryError));
            }

            if (result.Status.StatusCode != (int)HttpStatusCode.OK)
            {
                logger.LogError("error in SabtAsnadService: {Status}", result.Status.Message);
                return Result.Failure<CompanyInformation>(new Error("-1", ErrorMessage, ErrorType.InquiryError));
            }

            if (result.Result.Status.StatusCode != (int)HttpStatusCode.OK)
            {
                logger.LogError("Error in SabtAsnadService: {Message}", result.Result.Status.Message);
                return Result.Failure<CompanyInformation>(new Error("-1", ErrorMessage, ErrorType.InquiryError));
            }

            return Result.Success(result.Result.Data.TheCCompany.ToCompanyInformation());
        }
        catch (FlurlHttpException ex)
        {
            string code = (ex.StatusCode is null ? (int)HttpStatusCode.NoContent : ex.StatusCode!).ToString();
            logger.LogError(ex, nameof(SabtAsnadService));
            return Result.Failure<CompanyInformation>(new Error(code!, ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(SabtAsnadService));
            return Result.Failure<CompanyInformation>(new Error("-1", ErrorMessage, ErrorType.Failure));
        }
    }
}
