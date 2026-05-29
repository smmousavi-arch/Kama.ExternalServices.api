using System.Net;
using Flurl;
using Flurl.Http;
using Kama.Domain;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.DocumentFlowChange.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.IsManager.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Shared;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.GetInquiryByNationalCode.Shared;

internal sealed class SabteAsnadVaAmlakApiManagementService(
    IOptionsMonitor<SabteAsnadVaAmlakOptions> optionsMonitor,
    ILogger<SabteAsnadVaAmlakApiManagementService> logger) : ISabteAsnadVaAmlakService
{
    private const string InquiryPath = "/gateway/ctx/gw/CCompany/ssaair/1.0/GetLatestInfo";
    private const string LegalPersonReviewBasePath = "/gateway/ctx/gw/CLPLegalPersonReview/ssaair/1.0";
    private const string IsManagerPath = "/gateway/ctx/gw/IsManager/Eadlir/1.0/IsManager";
    private const string DocumentFlowChangePath = "/gateway/ctx/gw/parvandehsherkatha/1.0/CLPLegalPersonReview";

    private const string ErrorMessage = "مشکلی در استعلام اطلاعات ثبت اسناد و املاک وجود دارد، لطفا با راهبر سامانه تماس بگیرید.";

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            SabteAsnadVaAmlakOptions options = optionsMonitor.CurrentValue;
            IFlurlResponse response = await options.ApiManagementHost
                .AppendPathSegment(InquiryPath)
                .WithHeader("bundle-id", options.ApiManagementBundleId)
                .WithHeader("USER_KEY", options.ApiManagementUserKey)
                .PostJsonAsync(new { TheCCompany = new { NationalCode = string.Empty } }, cancellationToken: cancellationToken);

            return response.StatusCode == (int)HttpStatusCode.OK
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(SabteAsnadVaAmlakApiManagementService));
            return HealthCheckResult.Unhealthy();
        }
    }

    public async Task<Result<GetInquiryByNationalCodeResult>> GetInquiryByNationalCodeAsync(
        string nationalCode,
        string? name,
        CancellationToken cancellationToken)
    {
        SabteAsnadVaAmlakOptions options = optionsMonitor.CurrentValue;

        var requestContent = new
        {
            TheCCompany = new { NationalCode = nationalCode, Name = name ?? "" },
            UserName = options.ApiManagementUsername,
            PassWord = options.ApiManagementPassword
        };

        try
        {
            IFlurlResponse response = await options.ApiManagementHost
                .AppendPathSegment(InquiryPath)
                .WithHeader("bundle-id", options.ApiManagementBundleId)
                .WithHeader("USER_KEY", options.ApiManagementUserKey)
                .PostJsonAsync(requestContent, cancellationToken: cancellationToken);

            GatewayResponse<InquiryData>? body = await response.GetJsonAsync<GatewayResponse<InquiryData>>();
            if (body?.Result?.Data?.TheCCompany is null)
            {
                return Result.Failure<GetInquiryByNationalCodeResult>(new Error("-1", ErrorMessage, ErrorType.InquiryError));
            }

            InquiryCompanyResult company = body.Result.Data.TheCCompany;

            if (string.IsNullOrWhiteSpace(company.NationalCode))
            {
                return Result.Failure<GetInquiryByNationalCodeResult>(
                    new Error("-1", "استعلام مشخصات شخصیت حقوقی انجام شد ولی در پاسخ شناسه ملی دریافت نشد.", ErrorType.InquiryError));
            }

            return Result.Success(MapInquiry(company));
        }
        catch (FlurlHttpException ex)
        {
            logger.LogError(ex, nameof(SabteAsnadVaAmlakApiManagementService));
            string code = (ex.StatusCode ?? (int)HttpStatusCode.NoContent).ToString();
            return Result.Failure<GetInquiryByNationalCodeResult>(new Error(code, ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(SabteAsnadVaAmlakApiManagementService));
            return Result.Failure<GetInquiryByNationalCodeResult>(new Error("-1", ErrorMessage, ErrorType.Failure));
        }
    }

    public async Task<Result<LegalPersonReviewResult>> SendItemsInfoForLegalPersonReviewAsync(
        LegalPersonReviewOperation operation,
        LegalPersonReviewRequest model,
        CancellationToken cancellationToken)
    {
        SabteAsnadVaAmlakOptions options = optionsMonitor.CurrentValue;
        string operationPath = ResolveGatewayOperationPath(operation);
        string operationLabel = ResolveOperationLabel(operation);

        LegalPersonReviewWireRequest wireRequest = new()
        {
            UserName = options.ApiManagementUsername,
            PassWord = options.ApiManagementPassword,
            TheCLPLegalPersonReview = model
        };

        try
        {
            IFlurlResponse response = await options.ApiManagementHost
                .AppendPathSegment($"{LegalPersonReviewBasePath}/{operationPath}")
                .WithHeader("bundle-id", ResolveBundleId(options))
                .WithHeader("USER_KEY", ResolveUserKey(options))
                .PostJsonAsync(wireRequest, cancellationToken: cancellationToken);

            string? xTraceId = ExtractXTraceId(response);

            GatewayResponse<LegalPersonReviewWireResponse>? body = await response.GetJsonAsync<GatewayResponse<LegalPersonReviewWireResponse>>();

            return ParseLegalPersonReviewResponse(body, xTraceId, operationLabel);
        }
        catch (FlurlHttpException ex)
        {
            logger.LogError(ex, nameof(SabteAsnadVaAmlakApiManagementService));
            string code = (ex.StatusCode ?? (int)HttpStatusCode.NoContent).ToString();
            return Result.Failure<LegalPersonReviewResult>(
                new Error(code, $"خطا در ارسال درخواست {operationLabel}.", ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(SabteAsnadVaAmlakApiManagementService));
            return Result.Failure<LegalPersonReviewResult>(
                new Error("-1", $"خطا خارجی- مشکلی در ارسال درخواست به وب سرویس {operationLabel} پیش آمده است.", ErrorType.Failure));
        }
    }

    public async Task<Result<IsManagerResult>> IsManagerAsync(string nationalCode, CancellationToken cancellationToken)
    {
        SabteAsnadVaAmlakOptions options = optionsMonitor.CurrentValue;

        var requestContent = new
        {
            UserName = options.ApiManagementUsername,
            PassWord = options.ApiManagementPassword,
            NationalityCode = nationalCode
        };

        try
        {
            IFlurlResponse response = await options.ApiManagementHost
                .AppendPathSegment(IsManagerPath)
                .WithHeader("bundle-id", string.IsNullOrEmpty(options.IsManagerBundleId) ? options.ApiManagementBundleId : options.IsManagerBundleId)
                .WithHeader("USER_KEY", string.IsNullOrEmpty(options.IsManagerUserKey) ? options.ApiManagementUserKey : options.IsManagerUserKey)
                .PostJsonAsync(requestContent, cancellationToken: cancellationToken);

            string? xTraceId = ExtractXTraceId(response);

            GatewayResponse<IsManagerWireResponse>? body = await response.GetJsonAsync<GatewayResponse<IsManagerWireResponse>>();

            if (body?.Result?.Data is null)
            {
                IsManagerResult emptyResult = new() { XTraceID = xTraceId };
                return Result.Failure<IsManagerResult>(emptyResult, new Error("-1", "پاسخی از وب سرویس IsManager دریافت نشد.", ErrorType.InquiryError));
            }

            IsManagerWireResponse wire = body.Result.Data;

            if (wire.Result is { Successful: false } && string.Equals(wire.Result.Description, "notfound", StringComparison.OrdinalIgnoreCase))
            {
                return Result.Success(new IsManagerResult { IsManager = IsManagerStatus.خیر, XTraceID = xTraceId });
            }

            if (wire.Result is { Successful: false })
            {
                return Result.Failure<IsManagerResult>(
                    new Error("-1", wire.Result.Message ?? "خطا در سرویس IsManager.", ErrorType.InquiryError));
            }

            return Result.Success(new IsManagerResult { IsManager = wire.IsManagerInOtherCompany, XTraceID = xTraceId });
        }
        catch (FlurlHttpException ex)
        {
            logger.LogError(ex, nameof(SabteAsnadVaAmlakApiManagementService));
            string code = (ex.StatusCode ?? (int)HttpStatusCode.NoContent).ToString();
            return Result.Failure<IsManagerResult>(new Error(code, "خطا در سرویس IsManager.", ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(SabteAsnadVaAmlakApiManagementService));
            return Result.Failure<IsManagerResult>(new Error("-1", $"خطا ناشناخته با شرح: {ex.Message}", ErrorType.Failure));
        }
    }

    public async Task<Result<DocumentFlowChangeResult>> DocumentFlowChangeAsync(DateTime? inquiryDate, CancellationToken cancellationToken)
    {
        SabteAsnadVaAmlakOptions options = optionsMonitor.CurrentValue;
        string? jalaliDate = inquiryDate.HasValue ? new PersianDate(inquiryDate.Value).ToString() : null;

        var requestContent = new Dictionary<string, string?>
        {
            ["UserName"] = options.ApiManagementUsername,
            ["PassWord"] = options.ApiManagementPassword,
            ["ChangeDate"] = jalaliDate
        };

        try
        {
            IFlurlResponse response = await options.ApiManagementHost
                .AppendPathSegment(DocumentFlowChangePath)
                .WithHeader("bundle-id", string.IsNullOrEmpty(options.DocumentFlowChangeBundleId) ? options.ApiManagementBundleId : options.DocumentFlowChangeBundleId)
                .WithHeader("USER_KEY", string.IsNullOrEmpty(options.DocumentFlowChangeUserKey) ? options.ApiManagementUserKey : options.DocumentFlowChangeUserKey)
                .PostJsonAsync(requestContent, cancellationToken: cancellationToken);

            string? xTraceId = ExtractXTraceId(response);

            GatewayResponse<DocumentFlowChangeResult>? body = await response.GetJsonAsync<GatewayResponse<DocumentFlowChangeResult>>();

            DocumentFlowChangeResult result = body?.Result?.Data ?? new DocumentFlowChangeResult();
            result.XTraceID = xTraceId;

            if (body?.Result?.Data is null)
            {
                return Result.Failure<DocumentFlowChangeResult>(result, new Error("-1", "پاسخی از وب سرویس DocumentFlowChange دریافت نشد.", ErrorType.InquiryError));
            }

            return Result.Success(result);
        }
        catch (FlurlHttpException ex)
        {
            logger.LogError(ex, nameof(SabteAsnadVaAmlakApiManagementService));
            string code = (ex.StatusCode ?? (int)HttpStatusCode.NoContent).ToString();
            return Result.Failure<DocumentFlowChangeResult>(new Error(code, "خطا در سرویس DocumentFlowChange.", ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(SabteAsnadVaAmlakApiManagementService));
            return Result.Failure<DocumentFlowChangeResult>(new Error("-1", $"خطا ناشناخته با شرح: {ex.Message}", ErrorType.Failure));
        }
    }

    private static string ResolveGatewayOperationPath(LegalPersonReviewOperation operation) =>
        operation switch
        {
            LegalPersonReviewOperation.Request => "Issue",
            LegalPersonReviewOperation.Review => "Review",
            LegalPersonReviewOperation.Change => "Change",
            LegalPersonReviewOperation.Suspend => "AddSuspend",
            LegalPersonReviewOperation.RemoveSuspend => "RemoveSuspend",
            LegalPersonReviewOperation.Active => "Activate",
            LegalPersonReviewOperation.DeActive => "DeActivate",
            _ => throw new ArgumentOutOfRangeException(nameof(operation))
        };

    private static string ResolveOperationLabel(LegalPersonReviewOperation operation) =>
        operation switch
        {
            LegalPersonReviewOperation.Request => "ایجاد شناسه ملی",
            LegalPersonReviewOperation.Review => "بازبینی شناسه ملی",
            LegalPersonReviewOperation.Change => "اصلاح شناسه ملی",
            LegalPersonReviewOperation.Suspend => "تعلیق شناسه ملی",
            LegalPersonReviewOperation.RemoveSuspend => "رفع تعلیق شناسه ملی",
            LegalPersonReviewOperation.Active => "اعتباردهی شناسه ملی",
            LegalPersonReviewOperation.DeActive => "لغو اعتبار شناسه ملی",
            _ => "درخواست"
        };

    private static string ResolveBundleId(SabteAsnadVaAmlakOptions options) =>
        string.IsNullOrEmpty(options.LegalPersonReviewBundleId) ? options.ApiManagementBundleId : options.LegalPersonReviewBundleId;

    private static string ResolveUserKey(SabteAsnadVaAmlakOptions options) =>
        string.IsNullOrEmpty(options.LegalPersonReviewUserKey) ? options.ApiManagementUserKey : options.LegalPersonReviewUserKey;

    private static string? ExtractXTraceId(IFlurlResponse response) =>
        response.Headers.FirstOrDefault("X-Trace-Id");

    private static Result<LegalPersonReviewResult> ParseLegalPersonReviewResponse(
        GatewayResponse<LegalPersonReviewWireResponse>? body,
        string? xTraceId,
        string operationLabel)
    {
        if (body?.Result?.Data is null)
        {
            LegalPersonReviewResult empty = new() { XTraceID = xTraceId };
            return Result.Failure<LegalPersonReviewResult>(empty,
                new Error("-1", $"پاسخی از وب سرویس {operationLabel} دریافت نشد.", ErrorType.InquiryError));
        }

        LegalPersonReviewWireResponse wire = body.Result.Data;
        LegalPersonReviewResult result = wire.TheCLPLegalPersonReview ?? new LegalPersonReviewResult();
        result.XTraceID = xTraceId;

        string? code = wire.Result?.Code?.Trim();
        bool isSuccess = code is "1000" or "1010";

        if (isSuccess)
        {
            return Result.Success(result);
        }

        string message = wire.Result?.Message?.Replace("<br/><br/>", "&&") ?? "";
        string errorCode = !string.IsNullOrEmpty(message) && message.Contains("1007") ? "1007" : "-1";

        return Result.Failure<LegalPersonReviewResult>(result,
            new Error(errorCode, $"خطا خارجی وب سرویس {operationLabel}: {message}", ErrorType.InquiryError));
    }

    private static GetInquiryByNationalCodeResult MapInquiry(InquiryCompanyResult c) => new()
    {
        NationalCode = c.NationalCode,
        Name = c.Name,
        AddressDesc = c.AddressDesc,
        IsBranch = !string.IsNullOrEmpty(c.IsBranch) && bool.TryParse(c.IsBranch, out bool branch) && branch,
        IssuanceDate = c.IssuanceDate,
        LastChangeDate = c.LastChangeDate,
        PostCode = c.PostCode,
        RegisterDate = c.RegisterDate,
        RegisterNumber = c.RegisterNumber,
        TheCICompanyType = c.TheCICompanyType is null ? null : new CompanyTypeInfo
        {
            Code = c.TheCICompanyType.Code,
            Title = c.TheCICompanyType.Title
        },
        TheUnit = c.TheUnit is null ? null : new RegisterUnitInfo
        {
            Code = c.TheUnit.Code,
            UnitName = c.TheUnit.UnitName
        },
        TheObjectState = c.TheObjectState is null ? null : new ObjectStateInfo
        {
            Code = c.TheObjectState.Code,
            StateType = c.TheObjectState.StateType,
            Title = c.TheObjectState.Title
        },
        TheGeoLocation = c.TheGeoLocation is null ? null : new GeoLocationInfo
        {
            LocationCode = c.TheGeoLocation.LocationCode,
            LocationName = c.TheGeoLocation.LocationName,
            State = c.TheGeoLocation.State,
            LocationType = c.TheGeoLocation.LocationType
        },
        TheNAJAUnit = c.TheNAJAUnit is null ? null : new NajaUnitInfo
        {
            Code = c.TheNAJAUnit.Code,
            Title = c.TheNAJAUnit.Title,
            State = c.TheNAJAUnit.State
        }
    };
}
