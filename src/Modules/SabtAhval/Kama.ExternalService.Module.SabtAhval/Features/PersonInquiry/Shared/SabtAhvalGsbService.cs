using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Xml.Linq;
using Kama.Domain;
using Kama.ExternalService.Module.SabtAhval.Shared;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Module.SabtAhval.Features.PersonInquiry.Shared;

internal sealed class SabtAhvalGsbService(
    IHttpClientFactory httpClientFactory,
    IOptionsMonitor<SabtAhvalOptions> optionsMonitor,
    ILogger<SabtAhvalGsbService> logger) : ISabteAhvalService
{
    private const string SoapNs = "http://est";
    private const string EnvNs = "http://schemas.xmlsoap.org/soap/envelope/";
    private const string ErrorMessage = "مشکلی در استعلام اطلاعات وجود دارد،لطفا با راهبر سامانه تماس بگیرید.";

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
            logger.LogError(ex, nameof(SabtAhvalGsbService));
            return HealthCheckResult.Unhealthy();
        }
    }

    public async Task<Result<PersonInformation>> GetInformationAsync(
        string nationalCode,
        DateOnly birthDate,
        CancellationToken cancellationToken)
    {
        SabtAhvalOptions options = optionsMonitor.CurrentValue;
        int birthDateInt = int.Parse(birthDate.ToString("yyyyMMdd"));

        try
        {
            string soapBody = BuildGetEstelam3Envelope(options, nationalCode, birthDateInt);
            string xml = await PostSoapAsync(soapBody, "getEstelam3", cancellationToken);
            return ParseGetEstelam3Response(xml, nationalCode);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, nameof(SabtAhvalGsbService));
            return Result.Failure<PersonInformation>(new Error(((int)ex.StatusCode.GetValueOrDefault(HttpStatusCode.NoContent)).ToString(), ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(SabtAhvalGsbService));
            return Result.Failure<PersonInformation>(new Error("-1", ErrorMessage, ErrorType.Failure));
        }
    }

    public async Task<Result<byte[]>> GetImageAsync(
        string nationalCode,
        string serialNumber,
        CancellationToken cancellationToken)
    {
        const string errorMessage = "مشکلی در دریافت تصویر فرد وجود دارد،لطفا با راهبر سامانه تماس بگیرید.";
        SabtAhvalOptions options = optionsMonitor.CurrentValue;

        try
        {
            string soapBody = BuildGetImageSmartEnvelope(options, nationalCode, serialNumber);
            string xml = await PostSoapAsync(soapBody, "getImageSmart", cancellationToken);
            return ParseGetImageSmartResponse(xml, errorMessage);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, nameof(SabtAhvalGsbService));
            return Result.Failure<byte[]>(new Error(((int)ex.StatusCode.GetValueOrDefault(HttpStatusCode.NoContent)).ToString(), errorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(SabtAhvalGsbService));
            return Result.Failure<byte[]>(new Error("-1", errorMessage, ErrorType.Failure));
        }
    }

    private HttpClient CreateClient()
    {
        SabtAhvalOptions options = optionsMonitor.CurrentValue;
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

    private string BuildGetEstelam3Envelope(SabtAhvalOptions o, string nationalCode, int birthDate) =>
        $"""
        <soapenv:Envelope xmlns:soapenv="{EnvNs}" xmlns:est="{SoapNs}">
          <soapenv:Header/>
          <soapenv:Body>
            <est:getEstelam3>
              <arg0>{o.Username}</arg0>
              <arg1>{o.Password}</arg1>
              <arg2>{o.OrgCode}</arg2>
              <arg3>{o.OrgToken}</arg3>
              <arg4>
                <nin>{nationalCode}</nin>
                <birthDate>{birthDate}</birthDate>
              </arg4>
            </est:getEstelam3>
          </soapenv:Body>
        </soapenv:Envelope>
        """;

    private string BuildGetImageSmartEnvelope(SabtAhvalOptions o, string nationalCode, string serialNumber) =>
        $"""
        <soapenv:Envelope xmlns:soapenv="{EnvNs}" xmlns:est="{SoapNs}">
          <soapenv:Header/>
          <soapenv:Body>
            <est:getImageSmart>
              <arg0>{o.Username}</arg0>
              <arg1>{o.Password}</arg1>
              <arg2>{o.OrgCode}</arg2>
              <arg3>{o.OrgToken}</arg3>
              <arg4>{nationalCode}</arg4>
              <arg5>{serialNumber}</arg5>
            </est:getImageSmart>
          </soapenv:Body>
        </soapenv:Envelope>
        """;

    private Result<PersonInformation> ParseGetEstelam3Response(string xml, string nationalCode)
    {
        var doc = XDocument.Parse(xml);

        XElement? returnEl = doc.Descendants("return").FirstOrDefault();
        if (returnEl is null)
        {
            logger.LogError("GSB SabtAhval: missing <return> element in response");
            return Result.Failure<PersonInformation>(new Error("-1", ErrorMessage, ErrorType.InquiryError));
        }

        string ninStr = returnEl.Element("nin")?.Value ?? "0";
        long nin = long.TryParse(ninStr, out long parsedNin) ? parsedNin : 0;

        if (nin == 0)
        {
            string? message = returnEl.Elements("message").Select(e => e.Value).FirstOrDefault();
            string? exceptionMessage = returnEl.Element("exceptionMessage")?.Value;
            return HandlePersonNotFound(nationalCode, message, exceptionMessage);
        }

        string birthDateRaw = returnEl.Element("birthDate")?.Value ?? "0";
        string birthDateJalali = birthDateRaw.Length == 8
            ? $"{birthDateRaw[..4]}-{birthDateRaw.Substring(4, 2)}-{birthDateRaw.Substring(6, 2)}"
            : string.Empty;

        int gender = int.TryParse(returnEl.Element("gender")?.Value, out int g) && g == 0 ? 1 : g;
        bool isDead = returnEl.Element("deathStatus")?.Value != "0";

        string firstName = DecodeBase64Utf8(returnEl.Element("name")?.Value);
        string lastName = DecodeBase64Utf8(returnEl.Element("family")?.Value);
        string fatherName = DecodeBase64Utf8(returnEl.Element("fatherName")?.Value);
        string bcNumber = returnEl.Element("shenasnameNo")?.Value ?? string.Empty;
        string serialNumber = returnEl.Element("shenasnameSerial")?.Value ?? string.Empty;

        return Result.Success(new PersonInformation
        {
            FirstName = firstName,
            LastName = lastName,
            FatherName = fatherName,
            BCNumber = bcNumber,
            IsDead = isDead,
            NationalCode = nationalCode,
            Gender = gender,
            BirthDateJalali = birthDateJalali,
            SerialNumber = serialNumber
        });
    }

    private Result<byte[]> ParseGetImageSmartResponse(string xml, string errorMessage)
    {
        var doc = XDocument.Parse(xml);

        XElement? returnEl = doc.Descendants("return").FirstOrDefault();
        if (returnEl is null)
        {
            logger.LogError("GSB SabtAhval: missing <return> element in getImageSmart response");
            return Result.Failure<byte[]>(new Error("-1", errorMessage, ErrorType.InquiryError));
        }

        string? imageBase64 = returnEl.Element("image")?.Value;
        if (!string.IsNullOrEmpty(imageBase64))
        {
            return Convert.FromBase64String(imageBase64);
        }

        string? msg = returnEl.Elements("message").Select(e => e.Value).FirstOrDefault();
        if (!string.IsNullOrEmpty(msg))
        {
            logger.LogError("GSB SabtAhval getImageSmart error: {Message}", msg);
        }

        return Result.Failure<byte[]>(new Error("-1", errorMessage, ErrorType.InquiryError));
    }

    private static string DecodeBase64Utf8(string? base64) =>
        string.IsNullOrEmpty(base64)
            ? string.Empty
            : Encoding.UTF8.GetString(Convert.FromBase64String(base64));

    private static Result<PersonInformation> HandlePersonNotFound(string nationalCode, string? message, string? exceptionMessage) =>
        message switch
        {
            "err.record.not.found" or "IS_EXCEPTED" =>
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
            "is_excepted" => HandleIsExcepted(nationalCode, exceptionMessage),
            "sanad.is.suspended" or "cancellation.nin" or "sanad.is.issued" or "sanad.is.marked" =>
                Result.Failure<PersonInformation>(new Error("-1", "اطلاعات هویتی فرد نیاز به بررسی دارد.", ErrorType.InquiryError)),
            _ =>
                Result.Failure<PersonInformation>(new Error("210", "درحال حاضر امکان برقراری ارتباط با ثبت احوال امکان پذیر نمی باشد.", ErrorType.InquiryError)),
        };

    private static Result<PersonInformation> HandleIsExcepted(string nationalCode, string? exceptionMessage) =>
        exceptionMessage switch
        {
            "he.she.is.martyr" =>
                Result.Success(new PersonInformation { NationalCode = nationalCode, IsDead = true }),
            "sanad.is.suspended" or "cancellation.nin" or "sanad.is.issued" or "sanad.is.marked" =>
                Result.Failure<PersonInformation>(new Error("-1", "اطلاعات هویتی فرد نیاز به بررسی دارد.", ErrorType.InquiryError)),
            _ =>
                Result.Failure<PersonInformation>(new Error("-1", "اطلاعات فرد یافت نشد.", ErrorType.NotFound))
        };
}
