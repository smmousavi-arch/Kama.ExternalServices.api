using System.Net;
using Flurl;
using Flurl.Http;
using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Module.Shahkar.Features.ValidateCellPhone.Shared;

internal sealed class ShahkarService(
    IOptionsMonitor<ShahkarOptions> optionsMonitor,
    ILogger<ShahkarService> logger,
    IDateTimeProvider dateTimeProvider) : IShahkarService
{
    private const string ErrorMessage = "مشکلی در استعلام اطلاعات وجود دارد،لطفا با راهبر سامانه تماس بگیرید.";
    private const string Path = "/services/GetIDMatching";

    public async Task<Result> ValidateAsync(
        string nationalCode,
        string cellPhone,
        CancellationToken cancellationToken)
    {
        try
        {
            IFlurlResponse response = await optionsMonitor.CurrentValue.Host
                .AppendPathSegment(Path)
                .WithTimeout(10)
                .WithBasicAuth(username: optionsMonitor.CurrentValue.Username, password: optionsMonitor.CurrentValue.Password)
                .PostJsonAsync(new
                {
                    serviceType = 2,
                    identificationType = 0,
                    requestId = MakeRequestId(),
                    serviceNumber = cellPhone,
                    identificationNo = nationalCode
                }, cancellationToken: cancellationToken);

            InquiryCellPhoneResponse result = await response.GetJsonAsync<InquiryCellPhoneResponse>();

            return ValidateResponse(result);
        }
        catch (FlurlHttpException ex)
        {
            string code = (ex.StatusCode is null ? (int)HttpStatusCode.NoContent : ex.StatusCode!).ToString();
            logger.LogError(ex, nameof(ShahkarService));
            return Result.Failure<InquiryCellPhoneResponse>(new Error(code!, ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(ShahkarService));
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
            return Result.Failure(Error.InquiryError("-1", ErrorMessage));
        }

        if (result.Result.Data.Response != 200)
        {
            logger.LogError("ErrorMessage : {Error}", result.Result.Data.Comment);
            return Result.Failure(Error.InquiryError("-1", "شماره موبایل مورد تایید نیست."));
        }

        return Result.Success();
    }

    private string MakeRequestId()
    {
        string timeStamp = dateTimeProvider.Now.ToString("yyyyMMddHHmmssffffff");
        return $"{optionsMonitor.CurrentValue.SecurityCode}{timeStamp}";
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            IFlurlResponse response = await optionsMonitor.CurrentValue.Host
                .AppendPathSegment(Path)
                .WithTimeout(10)
                .WithBasicAuth(username: optionsMonitor.CurrentValue.Username, password: optionsMonitor.CurrentValue.Password)
                .PostJsonAsync(new
                {
                    serviceType = 2,
                    identificationType = 0,
                    requestId = "23324324"
                }, cancellationToken: cancellationToken);

            return response.StatusCode == 200
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(ShahkarService));
            return HealthCheckResult.Unhealthy();
        }
    }
}
