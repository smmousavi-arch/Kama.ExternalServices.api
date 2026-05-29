using System.Net;
using System.Text;
using Flurl;
using Flurl.Http;
using Kama.Domain;
using Kama.ExternalService.Module.SabtAhval.Shared;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Module.SabtAhval.Features.PersonInquiry.Shared;

internal sealed class SabtAhvalApiManagementService(
    IOptionsMonitor<SabtAhvalOptions> optionsMonitor,
    ILogger<SabtAhvalApiManagementService> logger) : ISabteAhvalService
{
    private const string ErrorMessage = "مشکلی در استعلام اطلاعات وجود دارد،لطفا با راهبر سامانه تماس بگیرید.";

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        const string path = "/gateway/ctx/gw/sazmansabtahval/1.0/getEstelam3T";

        try
        {
            IFlurlResponse response = await optionsMonitor.CurrentValue.ApiManagementHost
                .AppendPathSegment(path)
                .WithHeader("bundle-id", optionsMonitor.CurrentValue.ApiManagementBundleId)
                .WithHeader("USER_KEY", optionsMonitor.CurrentValue.ApiManagementUserKey)
                .PostJsonAsync(new { nin = string.Empty }, cancellationToken: cancellationToken);

            return response.StatusCode == 200
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(SabtAhvalApiManagementService));
            return HealthCheckResult.Unhealthy();
        }
    }

    public async Task<Result<PersonInformation>> GetInformationAsync(
        string nationalCode,
        DateOnly birthDate,
        CancellationToken cancellationToken)
    {
        const string path = "/gateway/ctx/gw/sazmansabtahval/1.0/getEstelam3T";

        try
        {
            IFlurlResponse response = await optionsMonitor.CurrentValue.ApiManagementHost
                .AppendPathSegment(path)
                .WithHeader("bundle-id", optionsMonitor.CurrentValue.ApiManagementBundleId)
                .WithHeader("USER_KEY", optionsMonitor.CurrentValue.ApiManagementUserKey)
                .PostJsonAsync(new { nin = nationalCode }, cancellationToken: cancellationToken);

            GatewayResponse<Estelam3TData>? result = await response.GetJsonAsync<GatewayResponse<Estelam3TData>>();

            if (result is null)
            {
                logger.LogError("error in SabtAhvalApiManagementService: {Message}", "response is null");
                return Result.Failure<PersonInformation>(new Error("-1", ErrorMessage, ErrorType.InquiryError));
            }

            if (result.Status.StatusCode != (int)HttpStatusCode.OK)
            {
                logger.LogError("error in SabtAhvalApiManagementService: {Status}", result.Status.Message);
                return Result.Failure<PersonInformation>(new Error("-1", ErrorMessage, ErrorType.InquiryError));
            }

            if (result.Result.Status.StatusCode != (int)HttpStatusCode.OK)
            {
                logger.LogError("Error in SabtAhvalApiManagementService: {Message}", result.Result.Status.Message);
                return Result.Failure<PersonInformation>(new Error("-1", ErrorMessage, ErrorType.InquiryError));
            }

            Estelam3TPersonInfo? info = result.Result.Data.GetEstelam3TResponse.Return.Estelam3TPersonInfoResult;

            if (info is null || string.IsNullOrEmpty(info.Nin) || info.Nin == "0")
            {
                string? errorMsg = result.Result.Data.GetEstelam3TResponse.Return.ServiceStatus.FirstOrDefault()?.Message;
                return HandlePersonNotFound(nationalCode, errorMsg);
            }

            string birthDateJalali = info.BirthDate?.Length == 8
                ? $"{info.BirthDate[..4]}-{info.BirthDate.Substring(4, 2)}-{info.BirthDate.Substring(6, 2)}"
                : info.BirthDate ?? string.Empty;

            int gender = int.TryParse(info.Gender, out int g) && g == 0 ? 1 : g;

            return Result.Success(new PersonInformation
            {
                FirstName = Encoding.UTF8.GetString(info.Name),
                LastName = Encoding.UTF8.GetString(info.Family),
                FatherName = Encoding.UTF8.GetString(info.FatherName),
                BCNumber = info.ShenasnameNo,
                IsDead = info.DeathStatus.FirstOrDefault() != "0",
                NationalCode = nationalCode,
                Gender = gender,
                BirthDateJalali = birthDateJalali,
                SerialNumber = info.ShenasnameSerial
            });
        }
        catch (FlurlHttpException ex)
        {
            string code = (ex.StatusCode is null ? (int)HttpStatusCode.NoContent : ex.StatusCode!).ToString();
            logger.LogError(ex, nameof(SabtAhvalApiManagementService));
            return Result.Failure<PersonInformation>(new Error(code!, ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(SabtAhvalApiManagementService));
            return Result.Failure<PersonInformation>(new Error("-1", ErrorMessage, ErrorType.Failure));
        }
    }

    private static Result<PersonInformation> HandlePersonNotFound(string nationalCode, string? message) =>
        message switch
        {
            "err.record.not.found" or "is_excepted" =>
                Result.Failure<PersonInformation>(new Error("-1", "اطلاعات فرد یافت نشد.", ErrorType.NotFound)),
            "inquiry.inquiry.required" or "result.rec.invisible" or "result.rec.review"
            or "result.rec.return" or "error.in.person.info.reading" =>
                Result.Failure<PersonInformation>(new Error("-1", "اطلاعات هویتی فرد نیاز به بررسی دارد.", ErrorType.InquiryError)),
            "login.time.deny" =>
                Result.Failure<PersonInformation>(new Error("210", "درحال حاضر امکان برقراری ارتباط با ثبت احوال امکان پذیر نمی باشد.", ErrorType.InquiryError)),
            "inquiry.outof.max.daily.request" =>
                Result.Failure<PersonInformation>(new Error("251", "تعداد استعلام روزانه شما به پایان رسیده است.", ErrorType.InquiryError)),
            "err.cancellation.nin" =>
                Result.Failure<PersonInformation>(new Error("310", "اطلاعات هویتی فرد نیاز به بررسی دارد.", ErrorType.InquiryError)),
            "he.she.is.martyr" =>
                Result.Success(new PersonInformation { NationalCode = nationalCode, IsDead = true }),
            "sanad.is.suspended" or "cancellation.nin" or "sanad.is.issued" or "sanad.is.marked" =>
                Result.Failure<PersonInformation>(new Error("-1", "اطلاعات هویتی فرد نیاز به بررسی دارد.", ErrorType.InquiryError)),
            _ =>
                Result.Failure<PersonInformation>(new Error("210", "درحال حاضر امکان برقراری ارتباط با ثبت احوال امکان پذیر نمی باشد.", ErrorType.InquiryError)),
        };

    public async Task<Result<byte[]>> GetImageAsync(
        string nationalCode,
        string serialNumber,
        CancellationToken cancellationToken)
    {
        const string path = "/gateway/ctx/gw/sabtahvalNIX/1.0/getImageSmart";
        const string errorMessage = "مشکلی در دریافت تصویر فرد وجود دارد،لطفا با راهبر سامانه تماس بگیرید.";

        try
        {
            IFlurlResponse response = await optionsMonitor.CurrentValue.ApiManagementHost
                .AppendPathSegment(path)
                .WithHeader("bundle-id", optionsMonitor.CurrentValue.ApiManagementBundleId)
                .WithHeader("USER_KEY", optionsMonitor.CurrentValue.ApiManagementUserKey)
                .PostJsonAsync(new { arg4 = nationalCode, arg5 = serialNumber }, cancellationToken: cancellationToken);

            GatewayResponse<ImageSmartData>? imageResponse = await response.GetJsonAsync<GatewayResponse<ImageSmartData>>();

            if (imageResponse is null)
            {
                return Result.Failure<byte[]>(new Error("-1", errorMessage, ErrorType.InquiryError));
            }

            ImageSmartReturn imageReturn = imageResponse.Result.Data.GetImageSmartResponse.Return;

            if (!string.IsNullOrWhiteSpace(imageReturn.Message))
            {
                logger.LogError("ErrorMessage : {Error}", imageReturn.Message);
                return Result.Failure<byte[]>(new Error("-1", errorMessage, ErrorType.InquiryError));
            }

            return imageReturn.Image;
        }
        catch (FlurlHttpException ex)
        {
            string code = (ex.StatusCode is null ? (int)HttpStatusCode.NoContent : ex.StatusCode!).ToString();
            return Result.Failure<byte[]>(new Error(code!, errorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(SabtAhvalApiManagementService));
            return Result.Failure<byte[]>(new Error("-1", errorMessage, ErrorType.Failure));
        }
    }
}
