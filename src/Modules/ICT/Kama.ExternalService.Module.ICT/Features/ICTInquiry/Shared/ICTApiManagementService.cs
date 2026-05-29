using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Kama.Domain;
using Kama.ExternalService.Module.ICT.Shared;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.Shared;

internal sealed class IctApiManagementService(
    IHttpClientFactory httpClientFactory,
    IOptionsMonitor<IctOptions> optionsMonitor,
    ILogger<IctApiManagementService> logger) : IIctService
{
    private const string ErrorMessage = "مشکلی در ارتباط با سرویس ICT وجود دارد، لطفا با راهبر سامانه تماس بگیرید.";
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private static readonly string PresentingDailyTokenPath =
        "/gateway/ctx/gw/PresentingDailyReport/Mygovir/1.0/tokenMygov";
    private static readonly string PresentingDailyPath =
        "/gateway/ctx/gw/PresentingDailyReport/Mygovir/1.0/daily";
    private static readonly string OrganizationPersonTokenPath =
        "/gateway/ctx/gw/OrganizationPerson/1.0/tokenOrganizationPerson";
    private static readonly string AddPersonPath =
        "/gateway/ctx/gw/OrganizationPerson/1.0/addUser";
    private static readonly string UpdatePersonPath =
        "/gateway/ctx/gw/OrganizationPerson/1.0/updateOrganizationPerson/";
    private static readonly string DeletePersonPath =
        "/gateway/ctx/gw/OrganizationPerson/1.0/deleteByorganizationUserId";

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            IctOptions options = optionsMonitor.CurrentValue;
            string? token = await GetOrganizationPersonTokenAsync(options, cancellationToken);
            return string.IsNullOrEmpty(token)
                ? HealthCheckResult.Unhealthy()
                : HealthCheckResult.Healthy();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(IctApiManagementService));
            return HealthCheckResult.Unhealthy();
        }
    }

    public async Task<Result<IctExcelLink>> GetExcelLinkAsync(DateOnly date, CancellationToken cancellationToken)
    {
        try
        {
            IctOptions options = optionsMonitor.CurrentValue;
            string? token = await GetGsbIctTokenAsync(options, cancellationToken);
            if (string.IsNullOrEmpty(token))
            {
                return Result.Failure<IctExcelLink>(new Error("-1", "خطا در دریافت توکن سرویس ICT.", ErrorType.InquiryError));
            }

            using HttpClient client = CreateGsbClient(options, token);
            string dateStr = date.ToString("yyyy-MM-dd");

            using HttpResponseMessage step1Response = await client.GetAsync(
                $"{options.GsbIctHost}/ict/ParticipateDailyExcel?date={dateStr}", cancellationToken);

            if (!step1Response.IsSuccessStatusCode)
            {
                return Result.Failure<IctExcelLink>(new Error(
                    ((int)step1Response.StatusCode).ToString(), ErrorMessage, ErrorType.InquiryError));
            }

            string step1Content = await step1Response.Content.ReadAsStringAsync(cancellationToken);
            IctExcelLinkData? linkData = JsonSerializer.Deserialize<IctExcelLinkData>(step1Content, JsonOptions);

            if (linkData is null || string.IsNullOrWhiteSpace(linkData.Url))
            {
                return Result.Failure<IctExcelLink>(new Error("-1", "لینکی برای دانلود فایل اکسل در تاریخ انتخاب شده وجود ندارد.", ErrorType.InquiryError));
            }

            string fileId = ExtractFileId(linkData.Url);
            if (string.IsNullOrEmpty(fileId))
            {
                return Result.Failure<IctExcelLink>(new Error("-1", "شناسه فایل اکسل قابل استخراج نمی\u200Cباشد.", ErrorType.InquiryError));
            }

            using HttpResponseMessage step2Response = await client.GetAsync(
                $"{options.GsbIctHost}/ict/FileDownload/{fileId}", cancellationToken);

            if (!step2Response.IsSuccessStatusCode)
            {
                return Result.Failure<IctExcelLink>(new Error(
                    ((int)step2Response.StatusCode).ToString(), ErrorMessage, ErrorType.InquiryError));
            }

            byte[] excelData = await step2Response.Content.ReadAsByteArrayAsync(cancellationToken);

            return Result.Success(new IctExcelLink
            {
                FileName = linkData.FileName,
                Url = linkData.Url,
                ExcelData = excelData
            });
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, nameof(IctApiManagementService));
            return Result.Failure<IctExcelLink>(new Error(
                ((int)ex.StatusCode.GetValueOrDefault(HttpStatusCode.NoContent)).ToString(), ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(IctApiManagementService));
            return Result.Failure<IctExcelLink>(new Error("-1", ErrorMessage, ErrorType.Failure));
        }
    }

    public async Task<Result<IReadOnlyList<IctParticipateDaily>>> GetParticipateDailyAsync(DateOnly date, CancellationToken cancellationToken)
    {
        try
        {
            IctOptions options = optionsMonitor.CurrentValue;
            string? token = await GetGsbIctTokenAsync(options, cancellationToken);
            if (string.IsNullOrEmpty(token))
            {
                return Result.Failure<IReadOnlyList<IctParticipateDaily>>(new Error("-1", "خطا در دریافت توکن سرویس ICT.", ErrorType.InquiryError));
            }

            using HttpClient client = CreateGsbClient(options, token);
            string dateStr = date.ToString("yyyy-MM-dd");

            using HttpResponseMessage response = await client.GetAsync(
                $"{options.GsbIctTokenHost}/ict/ParticipateDaily?date={dateStr}", cancellationToken);

            response.EnsureSuccessStatusCode();

            string content = await response.Content.ReadAsStringAsync(cancellationToken);
            IReadOnlyList<IctParticipateDaily>? result =
                JsonSerializer.Deserialize<IReadOnlyList<IctParticipateDaily>>(content, JsonOptions);

            return Result.Success(result ?? (IReadOnlyList<IctParticipateDaily>)[]);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, nameof(IctApiManagementService));
            return Result.Failure<IReadOnlyList<IctParticipateDaily>>(new Error(
                ((int)ex.StatusCode.GetValueOrDefault(HttpStatusCode.NoContent)).ToString(), ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(IctApiManagementService));
            return Result.Failure<IReadOnlyList<IctParticipateDaily>>(new Error("-1", ErrorMessage, ErrorType.Failure));
        }
    }

    public async Task<Result<IReadOnlyList<IctParticipateDaily>>> GetParticipateDailyFromGatewayAsync(DateOnly date, CancellationToken cancellationToken)
    {
        try
        {
            IctOptions options = optionsMonitor.CurrentValue;
            string? token = await GetPresentingDailyTokenAsync(options, cancellationToken);
            if (string.IsNullOrEmpty(token))
            {
                return Result.Failure<IReadOnlyList<IctParticipateDaily>>(new Error("-1", "خطا در دریافت توکن سرویس ICT.", ErrorType.InquiryError));
            }

            using HttpClient client = httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromMinutes(5);
            string dateStr = date.ToString("yyyy-MM-dd");

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"{options.ApiManagementHost}{PresentingDailyPath}?date={dateStr}");

            request.Headers.Add("X_Authorization", $"Bearer {token}");
            request.Headers.Add("USER_KEY", options.PresentingDailyUserKey);
            request.Headers.Add("bundle-id", options.PresentingDailyBundleId);

            using HttpResponseMessage response = await client.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            string content = await response.Content.ReadAsStringAsync(cancellationToken);
            IctApiGatewayResponse<IReadOnlyList<IctParticipateDaily>>? responseJson =
                JsonSerializer.Deserialize<IctApiGatewayResponse<IReadOnlyList<IctParticipateDaily>>>(content, JsonOptions);

            if (responseJson?.Result?.Data is null)
            {
                IctApiGatewayStatus? status = responseJson?.Result?.Status;
                string msg = status is not null
                    ? $"statusCode: {status.StatusCode}, message: {status.Message}"
                    : ErrorMessage;
                return Result.Failure<IReadOnlyList<IctParticipateDaily>>(new Error("-1", msg, ErrorType.InquiryError));
            }

            return Result.Success(responseJson.Result.Data);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, nameof(IctApiManagementService));
            return Result.Failure<IReadOnlyList<IctParticipateDaily>>(new Error(
                ((int)ex.StatusCode.GetValueOrDefault(HttpStatusCode.NoContent)).ToString(), ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(IctApiManagementService));
            return Result.Failure<IReadOnlyList<IctParticipateDaily>>(new Error("-1", ErrorMessage, ErrorType.Failure));
        }
    }

    public async Task<Result<IctAddPersonResult>> AddPersonAsync(IctAddPerson person, CancellationToken cancellationToken)
    {
        try
        {
            IctOptions options = optionsMonitor.CurrentValue;
            string? token = await GetOrganizationPersonTokenAsync(options, cancellationToken);
            if (string.IsNullOrEmpty(token))
            {
                return Result.Failure<IctAddPersonResult>(new Error("-1", "خطا در دریافت توکن سرویس ICT.", ErrorType.InquiryError));
            }

            using HttpClient client = httpClientFactory.CreateClient();
            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{options.ApiManagementHost}{AddPersonPath}");

            request.Headers.Add("X_Authorization", $"Bearer {token}");
            request.Headers.Add("bundle-id", options.OrganizationPersonBundleId);
            request.Headers.Add("USER_KEY", options.OrganizationPersonUserKey);

            using var content = new MultipartFormDataContent();
            content.Add(new StringContent(person.LastName), "family");
            content.Add(new StringContent(person.FirstName), "name");
            content.Add(new StringContent(person.NationalCode), "nationalId");
            content.Add(new StringContent(person.OrganCode), "organCode");
            content.Add(new StringContent(person.OrganName), "organName");
            content.Add(new StringContent(person.Id.ToString()), "organizationPersonId");
            content.Add(new StringContent(person.Code.ToString()), "organizationUserId");
            content.Add(new StringContent($"{person.FirstName} {person.LastName}"), "organizationUserName");
            content.Add(new StringContent(person.PostTitle ?? ""), "postName");
            request.Content = content;

            using HttpResponseMessage response = await client.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            string responseString = await response.Content.ReadAsStringAsync(cancellationToken);
            IctApiGatewayResponse<IctAddPersonResult>? responseJson =
                JsonSerializer.Deserialize<IctApiGatewayResponse<IctAddPersonResult>>(responseString, JsonOptions);

            if (responseJson?.Result?.Data is null)
            {
                return Result.Failure<IctAddPersonResult>(new Error("-1", ErrorMessage, ErrorType.InquiryError));
            }

            return Result.Success(responseJson.Result.Data);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, nameof(IctApiManagementService));
            return Result.Failure<IctAddPersonResult>(new Error(
                ((int)ex.StatusCode.GetValueOrDefault(HttpStatusCode.NoContent)).ToString(), ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(IctApiManagementService));
            return Result.Failure<IctAddPersonResult>(new Error("-1", ErrorMessage, ErrorType.Failure));
        }
    }

    public async Task<Result<IctAddPersonResult>> EditPersonAsync(long code, IctEditPerson person, CancellationToken cancellationToken)
    {
        try
        {
            IctOptions options = optionsMonitor.CurrentValue;
            string? token = await GetOrganizationPersonTokenAsync(options, cancellationToken);
            if (string.IsNullOrEmpty(token))
            {
                return Result.Failure<IctAddPersonResult>(new Error("-1", "خطا در دریافت توکن سرویس ICT.", ErrorType.InquiryError));
            }

            using HttpClient client = httpClientFactory.CreateClient();
            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{options.ApiManagementHost}{UpdatePersonPath}{code}");

            request.Headers.Add("X_Authorization", $"Bearer {token}");
            request.Headers.Add("bundle-id", options.OrganizationPersonBundleId);
            request.Headers.Add("USER_KEY", options.OrganizationPersonUserKey);

            var body = new
            {
                family = person.LastName,
                name = person.FirstName,
                organizationUserName = $"{person.FirstName} {person.LastName}",
                postName = person.PostTitle ?? ""
            };

            request.Content = new StringContent(
                JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            using HttpResponseMessage response = await client.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            string responseString = await response.Content.ReadAsStringAsync(cancellationToken);
            IctApiGatewayResponse<IctAddPersonResult>? responseJson =
                JsonSerializer.Deserialize<IctApiGatewayResponse<IctAddPersonResult>>(responseString, JsonOptions);

            if (responseJson?.Result?.Data is null)
            {
                return Result.Failure<IctAddPersonResult>(new Error("-1", ErrorMessage, ErrorType.InquiryError));
            }

            if (!string.IsNullOrEmpty(responseJson.Result.Data.Msg))
            {
                return Result.Failure<IctAddPersonResult>(new Error("-1", responseJson.Result.Data.Msg, ErrorType.InquiryError));
            }

            return Result.Success(responseJson.Result.Data);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, nameof(IctApiManagementService));
            return Result.Failure<IctAddPersonResult>(new Error(
                ((int)ex.StatusCode.GetValueOrDefault(HttpStatusCode.NoContent)).ToString(), ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(IctApiManagementService));
            return Result.Failure<IctAddPersonResult>(new Error("-1", ErrorMessage, ErrorType.Failure));
        }
    }

    public async Task<Result> DeletePersonAsync(string code, CancellationToken cancellationToken)
    {
        try
        {
            IctOptions options = optionsMonitor.CurrentValue;
            string? token = await GetOrganizationPersonTokenAsync(options, cancellationToken);
            if (string.IsNullOrEmpty(token))
            {
                return Result.Failure(new Error("-1", "خطا در دریافت توکن سرویس ICT.", ErrorType.InquiryError));
            }

            using HttpClient client = httpClientFactory.CreateClient();
            using var request = new HttpRequestMessage(
                HttpMethod.Delete,
                $"{options.ApiManagementHost}{DeletePersonPath}?OrganizationUserId={code}");

            request.Headers.Add("X_Authorization", $"Bearer {token}");
            request.Headers.Add("bundle-id", options.OrganizationPersonBundleId);
            request.Headers.Add("USER_KEY", options.OrganizationPersonUserKey);

            using HttpResponseMessage response = await client.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            string responseString = await response.Content.ReadAsStringAsync(cancellationToken);
            IctApiGatewayResponse<IctAddPersonResult>? responseJson =
                JsonSerializer.Deserialize<IctApiGatewayResponse<IctAddPersonResult>>(responseString, JsonOptions);

            if (!string.IsNullOrEmpty(responseJson?.Result?.Data?.Msg))
            {
                return Result.Failure(new Error("-1", responseJson.Result.Data.Msg, ErrorType.InquiryError));
            }

            return Result.Success();
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, nameof(IctApiManagementService));
            return Result.Failure(new Error(
                ((int)ex.StatusCode.GetValueOrDefault(HttpStatusCode.NoContent)).ToString(), ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(IctApiManagementService));
            return Result.Failure(new Error("-1", ErrorMessage, ErrorType.Failure));
        }
    }

    private async Task<string?> GetGsbIctTokenAsync(IctOptions options, CancellationToken cancellationToken)
    {
        try
        {
            using HttpClient client = httpClientFactory.CreateClient();
            using var request = new HttpRequestMessage(
                HttpMethod.Post, $"{options.GsbIctTokenHost}/ict/Token");

            request.Headers.Add("Token", options.GsbIctStaticToken);
            request.Headers.Add("Authorization", options.GsbIctBasicAuth);

            using var content = new MultipartFormDataContent();
            content.Add(new StringContent("client_credentials"), "grant_type");
            request.Content = content;

            using HttpResponseMessage response = await client.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            string responseString = await response.Content.ReadAsStringAsync(cancellationToken);
            IctTokenData? token = JsonSerializer.Deserialize<IctTokenData>(responseString, JsonOptions);
            return token?.AccessToken;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "IctApiManagementService.GetGsbIctTokenAsync");
            return null;
        }
    }

    private async Task<string?> GetPresentingDailyTokenAsync(IctOptions options, CancellationToken cancellationToken)
    {
        try
        {
            using HttpClient client = httpClientFactory.CreateClient();
            using var request = new HttpRequestMessage(
                HttpMethod.Post, $"{options.ApiManagementHost}{PresentingDailyTokenPath}");

            request.Headers.Add("USER_KEY", options.PresentingDailyUserKey);
            request.Headers.Add("bundle-id", options.PresentingDailyBundleId);
            request.Headers.Add("X_Authorization", options.PresentingDailyBasicAuth);

            var formData = new List<KeyValuePair<string, string>>
            {
                new("grant_type", "client_credentials"),
                new("scope", "openid")
            };

            request.Content = new FormUrlEncodedContent(formData);

            using HttpResponseMessage response = await client.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            string responseString = await response.Content.ReadAsStringAsync(cancellationToken);
            IctApiGatewayResponse<IctTokenData>? responseJson =
                JsonSerializer.Deserialize<IctApiGatewayResponse<IctTokenData>>(responseString, JsonOptions);
            return responseJson?.Result?.Data?.AccessToken;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "IctApiManagementService.GetPresentingDailyTokenAsync");
            return null;
        }
    }

    private async Task<string?> GetOrganizationPersonTokenAsync(IctOptions options, CancellationToken cancellationToken)
    {
        try
        {
            using HttpClient client = httpClientFactory.CreateClient();
            using var request = new HttpRequestMessage(
                HttpMethod.Post, $"{options.ApiManagementHost}{OrganizationPersonTokenPath}");

            request.Headers.Add("X_Authorization", options.OrganizationPersonBasicAuth);
            request.Headers.Add("bundle-id", options.OrganizationPersonBundleId);
            request.Headers.Add("USER_KEY", options.OrganizationPersonUserKey);

            using var content = new MultipartFormDataContent();
            content.Add(new StringContent("client_credentials"), "grant_type");
            content.Add(new StringContent("openid"), "scope");
            request.Content = content;

            using HttpResponseMessage response = await client.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            string responseString = await response.Content.ReadAsStringAsync(cancellationToken);
            IctApiGatewayResponse<IctTokenData>? responseJson =
                JsonSerializer.Deserialize<IctApiGatewayResponse<IctTokenData>>(responseString, JsonOptions);
            return responseJson?.Result?.Data?.AccessToken;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "IctApiManagementService.GetOrganizationPersonTokenAsync");
            return null;
        }
    }

    private HttpClient CreateGsbClient(IctOptions options, string token)
    {
        HttpClient client = httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("Token", token);
        client.DefaultRequestHeaders.Authorization =
            AuthenticationHeaderValue.Parse(options.GsbIctBasicAuth);
        return client;
    }

    private static string ExtractFileId(string url)
    {
        const string prefix = "https://cmy.my.gov.ir/api/v1/file/download/";
        string path = url.Contains(prefix) ? url.Replace(prefix, "") : url;
        int qIndex = path.IndexOf('?', StringComparison.Ordinal);
        return qIndex >= 0 ? path[..qIndex] : path;
    }
}
