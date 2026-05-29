using System.Net;
using Flurl;
using Flurl.Http;
using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Module.Shahkar.Features.ValidateCellPhone.Shared;

internal sealed class ShahkarApiManagementService(
    IOptionsMonitor<ShahkarOptions> optionsMonitor,
    ILogger<ShahkarApiManagementService> logger) : IShahkarService
{
    private const string Path = "/gateway/ctx/gw/sazmantanzim/1.0/shahkar/ServiceIDmatching";
    private const string ErrorMessage = "مشکلی در استعلام اطلاعات وجود دارد،لطفا با راهبر سامانه تماس بگیرید.";

    public async Task<Result> ValidateAsync(
        string nationalCode,
        string cellPhone,
        CancellationToken cancellationToken)
    {
        try
        {
            IFlurlResponse response = await optionsMonitor.CurrentValue.ApiManagementHost
                .AppendPathSegment(Path)
                .WithHeader("bundle-id", optionsMonitor.CurrentValue.ApiManagementBundleId)
                .WithHeader("ext_username", optionsMonitor.CurrentValue.Username)
                .WithHeader("ext_password", optionsMonitor.CurrentValue.Password)
                .WithHeader("USER_KEY", optionsMonitor.CurrentValue.ApiManagementUserKey)
                .PostJsonAsync(new
                {
                    identificationNo = nationalCode,
                    serviceNumber = cellPhone
                }, cancellationToken: cancellationToken);

            InquiryCellPhoneResponse? result = await response.GetJsonAsync<InquiryCellPhoneResponse>();

            return ValidateResponse(result);
        }
        catch (FlurlHttpException ex)
        {
            string code = (ex.StatusCode is null ? (int)HttpStatusCode.NoContent : ex.StatusCode!).ToString();
            logger.LogError(ex, nameof(ShahkarApiManagementService));
            return Result.Failure(new Error(code!, ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(ShahkarApiManagementService));
            return Result.Failure(Error.Problem("-1", ErrorMessage));
        }
    }

    private Result ValidateResponse(InquiryCellPhoneResponse? result)
    {
        if (result is null)
        {
            return Result.Failure(Error.InquiryError("-1", ErrorMessage));
        }

        if (result.Status.StatusCode != (int)HttpStatusCode.OK)
        {
            logger.LogError("error in ShahkarApiManagementService: {Status}", result.Status.Message);
            return Result.Failure(Error.InquiryError("-1", ErrorMessage));
        }

        if (result.Result.Data.Response != 200 && result.Result.Data.Response != 600)
        {
            logger.LogError("error in ShahkarApiManagementService: {Comment}", result.Result.Data.Comment);
            return Result.Failure(Error.InquiryError("-1", "شماره موبایل مورد تایید نیست."));
        }

        return Result.Success();
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            IFlurlResponse response = await optionsMonitor.CurrentValue.ApiManagementHost
                .AppendPathSegment(Path)
                .WithHeader("bundle-id", optionsMonitor.CurrentValue.ApiManagementBundleId)
                .WithHeader("ext_username", optionsMonitor.CurrentValue.Username)
                .WithHeader("ext_password", optionsMonitor.CurrentValue.Password)
                .WithHeader("USER_KEY", optionsMonitor.CurrentValue.ApiManagementUserKey)
                .PostJsonAsync(new { identificationNo = string.Empty, serviceNumber = string.Empty }, cancellationToken: cancellationToken);

            return response.StatusCode == 200
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(ShahkarApiManagementService));
            return HealthCheckResult.Unhealthy();
        }
    }
}
