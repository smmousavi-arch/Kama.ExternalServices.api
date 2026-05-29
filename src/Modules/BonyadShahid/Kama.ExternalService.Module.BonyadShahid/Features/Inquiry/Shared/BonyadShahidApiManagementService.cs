using System.Net;
using Flurl;
using Flurl.Http;
using Kama.Domain;
using Kama.ExternalService.Module.BonyadShahid.Shared;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Module.BonyadShahid.Features.Inquiry.Shared;

internal sealed class BonyadShahidApiManagementService(
    IOptionsMonitor<BonyadShahidOptions> optionsMonitor,
    ILogger<BonyadShahidApiManagementService> logger) : IBonyadShahidService
{
    private const string Path = "/gateway/ctx/gw/GeneralIsgsInfo/1.0/GeneralIsgsInfo";
    private const string ErrorMessage = "مشکلی در استعلام اطلاعات بنیاد شهید وجود دارد، لطفا با راهبر سامانه تماس بگیرید.";

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            BonyadShahidOptions options = optionsMonitor.CurrentValue;
            IFlurlResponse response = await options.ApiManagementHost
                .AppendPathSegment(Path)
                .WithHeader("bundle-id", options.ApiManagementBundleId)
                .WithHeader("USER_KEY", options.ApiManagementUserKey)
                .PostJsonAsync(new
                {
                    UserName = options.ApiManagementUsername,
                    Password = options.ApiManagementPassword,
                    NationalCode = string.Empty
                }, cancellationToken: cancellationToken);

            return response.StatusCode == 200
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(BonyadShahidApiManagementService));
            return HealthCheckResult.Unhealthy();
        }
    }

    public async Task<Result<BonyadShahidInquiryResult>> GetInquiryAsync(
        string nationalCode,
        CancellationToken cancellationToken)
    {
        try
        {
            BonyadShahidOptions options = optionsMonitor.CurrentValue;
            IFlurlResponse response = await options.ApiManagementHost
                .AppendPathSegment(Path)
                .WithHeader("bundle-id", options.ApiManagementBundleId)
                .WithHeader("USER_KEY", options.ApiManagementUserKey)
                .PostJsonAsync(new
                {
                    UserName = options.ApiManagementUsername,
                    Password = options.ApiManagementPassword,
                    NationalCode = nationalCode
                }, cancellationToken: cancellationToken);

            GatewayResponse<SacrificialRootData>? gatewayResponse =
                await response.GetJsonAsync<GatewayResponse<SacrificialRootData>>();

            if (gatewayResponse?.Result?.Data?.GetIsgrInfoResponse?.GetIsgrInfoResult is null)
            {
                logger.LogError("BonyadShahidApiManagementService: null or empty response");
                return Result.Failure<BonyadShahidInquiryResult>(new Error("-1", ErrorMessage, ErrorType.InquiryError));
            }

            IsgrInfoResult result = gatewayResponse.Result.Data.GetIsgrInfoResponse.GetIsgrInfoResult;
            return ParseResult(result);
        }
        catch (FlurlHttpException ex)
        {
            string code = (ex.StatusCode ?? (int)HttpStatusCode.NoContent).ToString();
            logger.LogError(ex, nameof(BonyadShahidApiManagementService));
            return Result.Failure<BonyadShahidInquiryResult>(new Error(code, ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(BonyadShahidApiManagementService));
            return Result.Failure<BonyadShahidInquiryResult>(new Error("-1", ErrorMessage, ErrorType.Failure));
        }
    }

    private static Result<BonyadShahidInquiryResult> ParseResult(IsgrInfoResult result)
    {
        if (!result.IsError || result.ErrorCode == "3")
        {
            return Result.Success(MapToDomain(result));
        }

        if (result.ErrorCode == "2")
        {
            return Result.Failure<BonyadShahidInquiryResult>(
                new Error("2", "خطای نامشخص از وب سرویس بنیاد شهید و امور ایثارگران", ErrorType.InquiryError));
        }

        if (result.Message.Contains("limit exceeded", StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure<BonyadShahidInquiryResult>(
                new Error("429", "سهمیه مجاز استعلام از بنیاد شهید و امور ایثارگران به پایان رسیده است.", ErrorType.InquiryError));
        }

        return Result.Failure<BonyadShahidInquiryResult>(
            new Error("-1", "خطا در دریافت اطلاعات از بنیاد شهید و امور ایثارگران", ErrorType.InquiryError));
    }

    private static BonyadShahidInquiryResult MapToDomain(IsgrInfoResult r) => new()
    {
        ApplicantId = r.ApplicantId,
        IsAsr = r.IsAsr,
        IsAsrChild = r.IsAsrChild,
        IsAsrParent = r.IsAsrParent,
        IsAsrSibling = r.IsAsrSibling,
        IsAsrSpouse = r.IsAsrSpouse,
        CaptivityDurationDays = r.CaptivityDurationDays,
        ParentCaptivityDurationDays = r.ParentCaptivityDurationDays,
        SpouseCaptivityDurationDays = r.SpouseCaptivityDurationDays,
        IsAzd = r.IsAzd,
        IsAzdChild = r.IsAzdChild,
        IsAzdSpouse = r.IsAzdSpouse,
        IsJbz = r.IsJbz,
        IsJbzChild = r.IsJbzChild,
        IsJbzSpouse = r.IsJbzSpouse,
        JbzPercent = r.JbzPercent,
        ParentJbzPercent = r.ParentJbzPercent,
        SpouseJbzPercent = r.SpouseJbzPercent,
        IsMfq = r.IsMfq,
        IsMfqChild = r.IsMfqChild,
        IsMfqParent = r.IsMfqParent,
        IsMfqSibling = r.IsMfqSibling,
        IsMfqSpouse = r.IsMfqSpouse,
        IsShd = r.IsShd,
        IsShdChild = r.IsShdChild,
        IsShdParent = r.IsShdParent,
        IsShdRelated = r.IsShdRelated,
        IsShdSibling = r.IsShdSibling,
        IsShdSpouse = r.IsShdSpouse
    };
}
