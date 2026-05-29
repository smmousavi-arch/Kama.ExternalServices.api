using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Xml.Linq;
using Kama.Domain;
using Kama.ExternalService.Module.BonyadShahid.Shared;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Module.BonyadShahid.Features.Inquiry.Shared;

internal sealed class BonyadShahidGsbService(
    IHttpClientFactory httpClientFactory,
    IOptionsMonitor<BonyadShahidOptions> optionsMonitor,
    ILogger<BonyadShahidGsbService> logger) : IBonyadShahidService
{
    private const string SoapNs = "http://service.generalserviceps.bonyadshahid.ir/";
    private const string EnvNs = "http://schemas.xmlsoap.org/soap/envelope/";
    private const string ErrorMessage = "مشکلی در استعلام اطلاعات بنیاد شهید وجود دارد، لطفا با راهبر سامانه تماس بگیرید.";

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
            logger.LogError(ex, nameof(BonyadShahidGsbService));
            return HealthCheckResult.Unhealthy();
        }
    }

    public async Task<Result<BonyadShahidInquiryResult>> GetInquiryAsync(
        string nationalCode,
        CancellationToken cancellationToken)
    {
        BonyadShahidOptions options = optionsMonitor.CurrentValue;

        try
        {
            string envelope = BuildGetIsgrInfoEnvelope(options, nationalCode);
            string xml = await PostSoapAsync(envelope, "GetIsgrInfo", cancellationToken);
            return ParseGetIsgrInfoResponse(xml);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, nameof(BonyadShahidGsbService));
            return Result.Failure<BonyadShahidInquiryResult>(
                new Error(((int)ex.StatusCode.GetValueOrDefault(HttpStatusCode.NoContent)).ToString(), ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(BonyadShahidGsbService));
            return Result.Failure<BonyadShahidInquiryResult>(new Error("-1", ErrorMessage, ErrorType.Failure));
        }
    }

    private HttpClient CreateClient()
    {
        BonyadShahidOptions options = optionsMonitor.CurrentValue;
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

    private string BuildGetIsgrInfoEnvelope(BonyadShahidOptions o, string nationalCode) =>
        $"""
        <soapenv:Envelope xmlns:soapenv="{EnvNs}" xmlns:ser="{SoapNs}">
          <soapenv:Header/>
          <soapenv:Body>
            <ser:GetIsgrInfo>
              <arg0>
                <NationalCode>{nationalCode}</NationalCode>
                <UserName>{o.GsbServiceUsername}</UserName>
                <Password>{o.GsbServicePassword}</Password>
              </arg0>
            </ser:GetIsgrInfo>
          </soapenv:Body>
        </soapenv:Envelope>
        """;

    private Result<BonyadShahidInquiryResult> ParseGetIsgrInfoResponse(string xml)
    {
        var doc = XDocument.Parse(xml);

        XElement? returnEl = doc.Descendants("return").FirstOrDefault();
        if (returnEl is null)
        {
            logger.LogError("GSB BonyadShahid: missing <return> element in response");
            return Result.Failure<BonyadShahidInquiryResult>(new Error("-1", ErrorMessage, ErrorType.InquiryError));
        }

        bool isError = returnEl.Element("IsError")?.Value == "true";
        string errorCode = returnEl.Element("ErrorCode")?.Value ?? "";
        string message = returnEl.Element("Message")?.Value ?? "";

        if (!isError || errorCode == "3")
        {
            return Result.Success(MapFromXml(returnEl));
        }

        if (errorCode == "2")
        {
            return Result.Failure<BonyadShahidInquiryResult>(
                new Error("2", "خطای نامشخص از وب سرویس بنیاد شهید و امور ایثارگران", ErrorType.InquiryError));
        }

        if (message.Contains("limit exceeded", StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure<BonyadShahidInquiryResult>(
                new Error("429", "سهمیه مجاز استعلام از بنیاد شهید و امور ایثارگران به پایان رسیده است.", ErrorType.InquiryError));
        }

        return Result.Failure<BonyadShahidInquiryResult>(
            new Error("-1", "خطا در دریافت اطلاعات از بنیاد شهید و امور ایثارگران", ErrorType.InquiryError));
    }

    private static BonyadShahidInquiryResult MapFromXml(XElement el) => new()
    {
        ApplicantId = el.Element("ApplicantId")?.Value ?? "",
        IsAsr = el.Element("IsAsr")?.Value == "true",
        IsAsrChild = el.Element("IsAsrChild")?.Value == "true",
        IsAsrParent = el.Element("IsAsrParent")?.Value == "true",
        IsAsrSibling = el.Element("IsAsrSibling")?.Value == "true",
        IsAsrSpouse = el.Element("IsAsrSpouse")?.Value == "true",
        CaptivityDurationDays = ParseIntList(el, "CaptivityDurationDays"),
        ParentCaptivityDurationDays = ParseIntList(el, "ParentCaptivityDurationDays"),
        SpouseCaptivityDurationDays = ParseIntList(el, "SpouseCaptivityDurationDays"),
        IsAzd = el.Element("IsAzd")?.Value == "true",
        IsAzdChild = el.Element("IsAzdChild")?.Value == "true",
        IsAzdSpouse = el.Element("IsAzdSpouse")?.Value == "true",
        IsJbz = el.Element("IsJbz")?.Value == "true",
        IsJbzChild = el.Element("IsJbzChild")?.Value == "true",
        IsJbzSpouse = el.Element("IsJbzSpouse")?.Value == "true",
        JbzPercent = byte.TryParse(el.Element("JbzPercent")?.Value, out byte jbz) ? jbz : (byte)0,
        ParentJbzPercent = byte.TryParse(el.Element("ParentJbzPercent")?.Value, out byte pjbz) ? pjbz : (byte)0,
        SpouseJbzPercent = byte.TryParse(el.Element("SpouseJbzPercent")?.Value, out byte sjbz) ? sjbz : (byte)0,
        IsMfq = el.Element("IsMfq")?.Value == "true",
        IsMfqChild = el.Element("IsMfqChild")?.Value == "true",
        IsMfqParent = el.Element("IsMfqParent")?.Value == "true",
        IsMfqSibling = el.Element("IsMfqSibling")?.Value == "true",
        IsMfqSpouse = el.Element("IsMfqSpouse")?.Value == "true",
        IsShd = el.Element("IsShd")?.Value == "true",
        IsShdChild = el.Element("IsShdChild")?.Value == "true",
        IsShdParent = el.Element("IsShdParent")?.Value == "true",
        IsShdRelated = el.Element("IsShdRelated")?.Value == "true",
        IsShdSibling = el.Element("IsShdSibling")?.Value == "true",
        IsShdSpouse = el.Element("IsShdSpouse")?.Value == "true"
    };

    private static List<int> ParseIntList(XElement parent, string elementName) =>
        parent.Elements(elementName)
              .Select(e => int.TryParse(e.Value, out int v) ? v : 0)
              .ToList();
}
