using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using Kama.Domain;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.DocumentFlowChange.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.IsManager.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Shared;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.GetInquiryByNationalCode.Shared;

internal sealed class SabteAsnadVaAmlakGsbService(
    IHttpClientFactory httpClientFactory,
    IOptionsMonitor<SabteAsnadVaAmlakOptions> optionsMonitor,
    ILogger<SabteAsnadVaAmlakGsbService> logger) : ISabteAsnadVaAmlakService
{
    private const string EnvNs = "http://schemas.xmlsoap.org/soap/envelope/";
    private const string ErrorMessage = "مشکلی در استعلام اطلاعات ثبت اسناد و املاک وجود دارد، لطفا با راهبر سامانه تماس بگیرید.";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = null,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            using HttpClient client = CreateClient();
            using HttpResponseMessage response = await client.GetAsync(string.Empty, cancellationToken);
            return response.IsSuccessStatusCode
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(SabteAsnadVaAmlakGsbService));
            return HealthCheckResult.Unhealthy();
        }
    }

    public async Task<Result<GetInquiryByNationalCodeResult>> GetInquiryByNationalCodeAsync(
        string nationalCode,
        string? name,
        CancellationToken cancellationToken)
    {
        SabteAsnadVaAmlakOptions options = optionsMonitor.CurrentValue;

        try
        {
            string envelope = BuildEnvelope(options, nationalCode);
            string xml = await PostSoapAsync(envelope, "InquirySpecialByNationalCode", cancellationToken);
            return ParseResponse(xml);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, nameof(SabteAsnadVaAmlakGsbService));
            return Result.Failure<GetInquiryByNationalCodeResult>(
                new Error(((int)ex.StatusCode.GetValueOrDefault(HttpStatusCode.NoContent)).ToString(), ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(SabteAsnadVaAmlakGsbService));
            return Result.Failure<GetInquiryByNationalCodeResult>(new Error("-1", ErrorMessage, ErrorType.Failure));
        }
    }

    public async Task<Result<LegalPersonReviewResult>> SendItemsInfoForLegalPersonReviewAsync(
        LegalPersonReviewOperation operation,
        LegalPersonReviewRequest model,
        CancellationToken cancellationToken)
    {
        SabteAsnadVaAmlakOptions options = optionsMonitor.CurrentValue;
        string operationPath = ResolveGsbOperationPath(options, operation);
        string operationLabel = ResolveOperationLabel(operation);

        ApplyOperationDefaults(operation, model);

        LegalPersonReviewWireRequest wireRequest = new()
        {
            UserName = options.GsbServiceUsername,
            PassWord = options.GsbServicePassword,
            TheCLPLegalPersonReview = model
        };

        try
        {
            using HttpClient client = httpClientFactory.CreateClient();
            string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{options.GsbUsername}:{options.GsbPassword}"));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            string payload = JsonSerializer.Serialize(wireRequest, JsonOptions);
            using StringContent content = new(payload, Encoding.UTF8, "application/json");

            using HttpResponseMessage response = await client.PostAsync(operationPath, content, cancellationToken);
            string responseText = await response.Content.ReadAsStringAsync(cancellationToken);

            LegalPersonReviewWireResponse? wireResponse = JsonSerializer.Deserialize<LegalPersonReviewWireResponse>(responseText, JsonOptions);

            return ParseLegalPersonReviewResponse(wireResponse, operationLabel);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(SabteAsnadVaAmlakGsbService));
            return Result.Failure<LegalPersonReviewResult>(
                new Error("-1", $"خطا خارجی- مشکلی در ارسال درخواست به وب سرویس {operationLabel} پیش آمده است.", ErrorType.Failure));
        }
    }

    public async Task<Result<IsManagerResult>> IsManagerAsync(string nationalCode, CancellationToken cancellationToken)
    {
        SabteAsnadVaAmlakOptions options = optionsMonitor.CurrentValue;

        var requestContent = new
        {
            UserName = options.GsbServiceUsername,
            PassWord = options.GsbServicePassword,
            NationalityCode = nationalCode
        };

        try
        {
            using HttpClient client = httpClientFactory.CreateClient();
            string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{options.GsbUsername}:{options.GsbPassword}"));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            string payload = JsonSerializer.Serialize(requestContent, JsonOptions);
            using StringContent content = new(payload, Encoding.UTF8, "application/json");

            using HttpResponseMessage response = await client.PostAsync(options.GsbIsManagerEndpoint, content, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return Result.Failure<IsManagerResult>(
                    new Error(((int)response.StatusCode).ToString(), "خطا در اتصال به وب سرویس IsManager.", ErrorType.InquiryError));
            }

            string responseText = await response.Content.ReadAsStringAsync(cancellationToken);
            IsManagerWireResponse? wireResponse = JsonSerializer.Deserialize<IsManagerWireResponse>(responseText, JsonOptions);

            if (wireResponse?.Result is null)
            {
                return Result.Failure<IsManagerResult>(new Error("-1", "پاسخی دریافت نشد.", ErrorType.InquiryError));
            }

            if (!wireResponse.Result.Successful && string.Equals(wireResponse.Result.Description, "notfound", StringComparison.OrdinalIgnoreCase))
            {
                return Result.Success(new IsManagerResult { IsManager = IsManagerStatus.خیر });
            }

            if (!wireResponse.Result.Successful)
            {
                return Result.Failure<IsManagerResult>(
                    new Error("-1", wireResponse.Result.Message ?? "خطا در سرویس IsManager.", ErrorType.InquiryError));
            }

            return Result.Success(new IsManagerResult { IsManager = wireResponse.IsManagerInOtherCompany });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(SabteAsnadVaAmlakGsbService));
            return Result.Failure<IsManagerResult>(new Error("-1", $"خطا ناشناخته با شرح: {ex.Message}", ErrorType.Failure));
        }
    }

    public Task<Result<DocumentFlowChangeResult>> DocumentFlowChangeAsync(DateTime? inquiryDate, CancellationToken cancellationToken)
    {
        // Per upstream service: only ApiManagement provider supports DocumentFlowChange.
        return Task.FromResult(Result.Failure<DocumentFlowChangeResult>(
            new Error("-1", "DocumentFlowChange operation is not supported by the GSB provider.", ErrorType.Problem)));
    }

    private static string ResolveGsbOperationPath(SabteAsnadVaAmlakOptions options, LegalPersonReviewOperation operation) =>
        operation switch
        {
            LegalPersonReviewOperation.Request => options.GsbRequestNatinalCodeEndpoint,
            LegalPersonReviewOperation.Review => options.GsbReviewNatinalCodeEndpoint,
            LegalPersonReviewOperation.Change => options.GsbChangeNatinalCodeEndpoint,
            LegalPersonReviewOperation.Suspend => options.GsbAddSuspendNatinalCodeEndpoint,
            LegalPersonReviewOperation.RemoveSuspend => options.GsbRemoveSuspendNatinalCodeEndpoint,
            LegalPersonReviewOperation.Active => options.GsbActivateNatinalCodeEndpoint,
            LegalPersonReviewOperation.DeActive => options.GsbDeActivateNatinalCodeEndpoint,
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

    private static void ApplyOperationDefaults(LegalPersonReviewOperation operation, LegalPersonReviewRequest model)
    {
        switch (operation)
        {
            case LegalPersonReviewOperation.Request:
            case LegalPersonReviewOperation.Change:
                model.TheObjectStat = new ObjectStat { Code = "004178", State = State.None, Title = "" };
                break;
            case LegalPersonReviewOperation.Review:
                model.TheObjectStat = new ObjectStat { Code = "004178", State = State.None, Title = "" };
                model.ReasonRequest = "1";
                break;
        }
    }

    private static Result<LegalPersonReviewResult> ParseLegalPersonReviewResponse(LegalPersonReviewWireResponse? response, string operationLabel)
    {
        if (response?.Result is null)
        {
            return Result.Failure<LegalPersonReviewResult>(
                new Error("-1", $"پاسخی از وب سرویس {operationLabel} دریافت نشد.", ErrorType.InquiryError));
        }

        string? code = response.Result.Code?.Trim();
        bool isSuccessCode = code is "1000" or "1010";

        if (isSuccessCode)
        {
            return Result.Success(response.TheCLPLegalPersonReview ?? new LegalPersonReviewResult());
        }

        string errorMessage = $"خطا خارجی وب سرویس {operationLabel}: {response.Result.Message?.Replace("<br/><br/>", "&&")}";
        string errorCode = !string.IsNullOrEmpty(response.Result.Message) && response.Result.Message.Contains("1007") ? "1007" : "-1";

        return Result.Failure<LegalPersonReviewResult>(new Error(errorCode, errorMessage, ErrorType.InquiryError));
    }

    private HttpClient CreateClient()
    {
        SabteAsnadVaAmlakOptions options = optionsMonitor.CurrentValue;
        HttpClient client = httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(options.GsbEndpoint);
        string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{options.GsbUsername}:{options.GsbPassword}"));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
        return client;
    }

    private async Task<string> PostSoapAsync(string envelope, string soapAction, CancellationToken cancellationToken)
    {
        using HttpClient client = CreateClient();
        using StringContent content = new(envelope, Encoding.UTF8, "text/xml");
        content.Headers.Add("SOAPAction", $"\"{soapAction}\"");

        using HttpResponseMessage response = await client.PostAsync(string.Empty, content, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(cancellationToken);
    }

    private string BuildEnvelope(SabteAsnadVaAmlakOptions o, string nationalCode) =>
        $"""
        <soapenv:Envelope xmlns:soapenv="{EnvNs}" xmlns:ser="{o.GsbSoapNamespace}">
          <soapenv:Header/>
          <soapenv:Body>
            <ser:InquirySpecialByNationalCode>
              <arg0>
                <UserName>{o.GsbServiceUsername}</UserName>
                <PassWord>{o.GsbServicePassword}</PassWord>
                <NationalCode>{nationalCode}</NationalCode>
              </arg0>
            </ser:InquirySpecialByNationalCode>
          </soapenv:Body>
        </soapenv:Envelope>
        """;

    private Result<GetInquiryByNationalCodeResult> ParseResponse(string xml)
    {
        var doc = XDocument.Parse(xml);

        XElement? returnEl = doc.Descendants("return").FirstOrDefault();
        if (returnEl is null)
        {
            logger.LogError("SabteAsnadVaAmlakGsbService: missing <return> element in response");
            return Result.Failure<GetInquiryByNationalCodeResult>(new Error("-1", ErrorMessage, ErrorType.InquiryError));
        }

        bool successful = returnEl.Element("Successful")?.Value?.ToLower() == "true";
        string message = returnEl.Element("Message")?.Value ?? "";

        if (!successful)
        {
            return Result.Failure<GetInquiryByNationalCodeResult>(
                new Error("-1", string.IsNullOrWhiteSpace(message) ? ErrorMessage : message, ErrorType.InquiryError));
        }

        return Result.Success(MapFromXml(returnEl));
    }

    private static GetInquiryByNationalCodeResult MapFromXml(XElement el)
    {
        XElement? companyType = el.Element("TheCICompanyType");
        XElement? unit = el.Element("TheUnit");
        XElement? objectState = el.Element("TheObjectState");
        XElement? geoLocation = el.Element("TheGeoLocation");
        XElement? najaUnit = el.Element("TheNAJAUnit");

        return new GetInquiryByNationalCodeResult
        {
            NationalCode = el.Element("NationalCode")?.Value ?? "",
            Name = el.Element("Name")?.Value ?? "",
            AddressDesc = el.Element("AddressDesc")?.Value ?? "",
            EstablishmentDate = el.Element("EstablishmentDate")?.Value ?? "",
            FollowUpNo = el.Element("FollowUpNo")?.Value ?? "",
            IsBankRupt = el.Element("IsBankRupt")?.Value?.ToLower() == "true",
            IsBranch = el.Element("IsBranch")?.Value?.ToLower() == "true",
            IsBreakup = el.Element("IsBreakup")?.Value?.ToLower() == "true",
            IsSettle = el.Element("IsSettle")?.Value?.ToLower() == "true",
            IsSuspention = el.Element("IsSuspention")?.Value?.ToLower() == "true",
            IsTaxRestricted = el.Element("IsTaxRestricted")?.Value?.ToLower() == "true",
            LastChangeDate = el.Element("LastChangeDate")?.Value ?? "",
            PostCode = el.Element("PostCode")?.Value ?? "",
            RegisterDate = el.Element("RegisterDate")?.Value ?? "",
            IssuanceDate = el.Element("IssuanceDate")?.Value ?? "",
            RegisterNumber = el.Element("RegisterNumber")?.Value ?? "",
            State = el.Element("State")?.Value ?? "",
            LegalPersonType = el.Element("LegalPersonType")?.Value ?? "",
            RegisterUnit = el.Element("RegisterUnit")?.Value ?? "",
            Residency = el.Element("Residency")?.Value ?? "",
            BreakupDate = el.Element("BreakupDate")?.Value ?? "",
            SettleDate = el.Element("SettleDate")?.Value ?? "",
            TheCICompanyType = companyType is null ? null : new CompanyTypeInfo
            {
                Code = companyType.Element("Code")?.Value ?? "",
                Title = companyType.Element("Title")?.Value ?? ""
            },
            TheUnit = unit is null ? null : new RegisterUnitInfo
            {
                Code = unit.Element("Code")?.Value ?? "",
                UnitName = unit.Element("UnitName")?.Value ?? ""
            },
            TheObjectState = objectState is null ? null : new ObjectStateInfo
            {
                Code = objectState.Element("Code")?.Value ?? "",
                StateType = ParseNullableInt(objectState.Element("StateType")?.Value),
                Title = objectState.Element("Title")?.Value ?? ""
            },
            TheGeoLocation = geoLocation is null ? null : new GeoLocationInfo
            {
                LocationCode = geoLocation.Element("LocationCode")?.Value ?? "",
                LocationName = geoLocation.Element("LocationName")?.Value ?? "",
                State = ParseNullableInt(geoLocation.Element("State")?.Value),
                LocationType = ParseNullableInt(geoLocation.Element("LocationType")?.Value)
            },
            TheNAJAUnit = najaUnit is null ? null : new NajaUnitInfo
            {
                Code = najaUnit.Element("Code")?.Value ?? "",
                Title = najaUnit.Element("Title")?.Value ?? "",
                State = ParseNullableInt(najaUnit.Element("State")?.Value)
            }
        };
    }

    private static int? ParseNullableInt(string? value) =>
        int.TryParse(value, out int parsed) ? parsed : null;
}
