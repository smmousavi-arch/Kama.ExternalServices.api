using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Kama.Domain;
using Kama.ExternalService.Module.PostalCode.Shared;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.Shared;

internal sealed class PostalCodeGsbService(
    IHttpClientFactory httpClientFactory,
    IOptionsMonitor<PostalCodeOptions> optionsMonitor,
    ILogger<PostalCodeGsbService> logger) : IPostalCodeService
{
    private const string ErrorMessage = "مشکلی در استعلام آدرس کد پستی وجود دارد، لطفا با راهبر سامانه تماس بگیرید.";
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            using HttpClient client = CreateClient();
            using HttpResponseMessage response = await client.GetAsync("post/Token", cancellationToken);
            return response.IsSuccessStatusCode
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(PostalCodeGsbService));
            return HealthCheckResult.Unhealthy();
        }
    }

    public async Task<Result<PostalCodeAddress>> GetAddressByPostalCodeAsync(
        string postalCode,
        CancellationToken cancellationToken)
    {
        try
        {
            string? token = await GetTokenAsync(cancellationToken);
            if (string.IsNullOrEmpty(token))
            {
                return Result.Failure<PostalCodeAddress>(new Error("-1", "خطا در دریافت توکن سرویس کد پستی.", ErrorType.InquiryError));
            }

            using HttpClient client = CreateClient();
            client.DefaultRequestHeaders.Add("Token", token);

            var requestBody = new PostCodeBatchRequest
            {
                ClientBatchID = 11,
                PostCodes = [new PostCodeRequestItem { ClientRowID = 1, PostCode = postalCode }]
            };

            string json = JsonSerializer.Serialize(requestBody);
            using StringContent content = new(json, Encoding.UTF8, "application/json");
            using HttpResponseMessage response = await client.PostAsync("post/AddressByPostcode", content, cancellationToken);
            response.EnsureSuccessStatusCode();

            string responseString = await response.Content.ReadAsStringAsync(cancellationToken);
            AddressByPostCodeResponse? result = JsonSerializer.Deserialize<AddressByPostCodeResponse>(responseString, JsonOptions);

            return MapToAddress(result, postalCode);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, nameof(PostalCodeGsbService));
            return Result.Failure<PostalCodeAddress>(new Error(((int)ex.StatusCode.GetValueOrDefault(HttpStatusCode.NoContent)).ToString(), ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(PostalCodeGsbService));
            return Result.Failure<PostalCodeAddress>(new Error("-1", ErrorMessage, ErrorType.Failure));
        }
    }

    private async Task<string?> GetTokenAsync(CancellationToken cancellationToken)
    {
        try
        {
            PostalCodeOptions options = optionsMonitor.CurrentValue;
            using HttpClient client = CreateClient();

            var formData = new List<KeyValuePair<string, string>>
            {
                new("username", options.GsbServiceUsername),
                new("password", options.GsbServicePassword),
                new("grant_type", "password")
            };

            using FormUrlEncodedContent content = new(formData);
            using HttpResponseMessage response = await client.PostAsync("post/Token", content, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            string responseString = await response.Content.ReadAsStringAsync(cancellationToken);
            GnafTokenResponse? token = JsonSerializer.Deserialize<GnafTokenResponse>(responseString, JsonOptions);
            return token?.AccessToken;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "PostalCodeGsbService.GetTokenAsync");
            return null;
        }
    }

    public async Task<Result<PostalCodePosition>> GetAccuratePositionAsync(
        string postalCode,
        CancellationToken cancellationToken)
    {
        try
        {
            string? token = await GetTokenAsync(cancellationToken);
            if (string.IsNullOrEmpty(token))
            {
                return Result.Failure<PostalCodePosition>(new Error("-1", "خطا در دریافت توکن سرویس کد پستی.", ErrorType.InquiryError));
            }

            using HttpClient client = CreateClient();
            client.DefaultRequestHeaders.Add("Token", token);

            var requestBody = new PostCodeBatchRequest
            {
                ClientBatchID = 11,
                PostCodes = [new PostCodeRequestItem { ClientRowID = 1, PostCode = postalCode }]
            };

            string json = JsonSerializer.Serialize(requestBody);
            using StringContent content = new(json, Encoding.UTF8, "application/json");
            using HttpResponseMessage response = await client.PostAsync("post/AccuratePosition", content, cancellationToken);
            response.EnsureSuccessStatusCode();

            string responseString = await response.Content.ReadAsStringAsync(cancellationToken);
            AccuratePositionResponse? result = JsonSerializer.Deserialize<AccuratePositionResponse>(responseString, JsonOptions);

            if (result is null || result.ResCode != 0 || result.Data is null || result.Data.Count == 0)
            {
                return Result.Failure<PostalCodePosition>(Error.InquiryError("-1", "موقعیت کد پستی مورد نظر یافت نشد."));
            }

            AccuratePosition pos = result.Data[0].Result;
            return Result.Success(new PostalCodePosition(postalCode, pos.Lat, pos.Lon));
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, nameof(PostalCodeGsbService));
            return Result.Failure<PostalCodePosition>(new Error(((int)ex.StatusCode.GetValueOrDefault(HttpStatusCode.NoContent)).ToString(), ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(PostalCodeGsbService));
            return Result.Failure<PostalCodePosition>(new Error("-1", ErrorMessage, ErrorType.Failure));
        }
    }

    public async Task<Result<PostalCodeAddressString>> GetAddressStringByPostCodeAsync(
        string postalCode,
        CancellationToken cancellationToken)
    {
        try
        {
            string? token = await GetTokenAsync(cancellationToken);
            if (string.IsNullOrEmpty(token))
            {
                return Result.Failure<PostalCodeAddressString>(new Error("-1", "خطا در دریافت توکن سرویس کد پستی.", ErrorType.InquiryError));
            }

            using HttpClient client = CreateClient();
            client.DefaultRequestHeaders.Add("Token", token);

            var requestBody = new PostCodeBatchRequest
            {
                ClientBatchID = 11,
                PostCodes = [new PostCodeRequestItem { ClientRowID = 1, PostCode = postalCode }]
            };

            string json = JsonSerializer.Serialize(requestBody);
            using StringContent content = new(json, Encoding.UTF8, "application/json");
            using HttpResponseMessage response = await client.PostAsync("post/AddressStringByPostcode", content, cancellationToken);
            response.EnsureSuccessStatusCode();

            string responseString = await response.Content.ReadAsStringAsync(cancellationToken);
            AddressStringByPostcodeResponse? result = JsonSerializer.Deserialize<AddressStringByPostcodeResponse>(responseString, JsonOptions);

            if (result is null || result.ResCode != 0 || result.Data is null || result.Data.Count == 0)
            {
                return Result.Failure<PostalCodeAddressString>(Error.InquiryError("-1", "آدرس کد پستی مورد نظر یافت نشد."));
            }

            return Result.Success(new PostalCodeAddressString(postalCode, result.Data[0].Result.Value));
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, nameof(PostalCodeGsbService));
            return Result.Failure<PostalCodeAddressString>(new Error(((int)ex.StatusCode.GetValueOrDefault(HttpStatusCode.NoContent)).ToString(), ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(PostalCodeGsbService));
            return Result.Failure<PostalCodeAddressString>(new Error("-1", ErrorMessage, ErrorType.Failure));
        }
    }

    public async Task<Result<IReadOnlyList<PostalCodeValidationItem>>> ValidatePostalCodesAsync(
        IEnumerable<string> postalCodes,
        CancellationToken cancellationToken)
    {
        Task<PostalCodeValidationItem>[] tasks = postalCodes.Select(async postalCode =>
        {
            Result<PostalCodeAddress> result = await GetAddressByPostalCodeAsync(postalCode, cancellationToken);
            return new PostalCodeValidationItem(postalCode, result.IsSuccess);
        }).ToArray();

        PostalCodeValidationItem[] items = await Task.WhenAll(tasks);
        return Result.Success<IReadOnlyList<PostalCodeValidationItem>>(items);
    }

    private Result<PostalCodeAddress> MapToAddress(AddressByPostCodeResponse? result, string postalCode)
    {
        if (result is null)
        {
            return Result.Failure<PostalCodeAddress>(new Error("-1", ErrorMessage, ErrorType.InquiryError));
        }

        if (result.ResCode != 0)
        {
            logger.LogError("PostalCode GSB error: ResCode={ResCode}, ResMsg={ResMsg}", result.ResCode, result.ResMsg);
            return result.ResCode == 12
                ? Result.Failure<PostalCodeAddress>(new Error("12", "کد پستی معتبر نمی\u200Cباشد.", ErrorType.InquiryError))
                : Result.Failure<PostalCodeAddress>(new Error(result.ResCode.ToString(), ErrorMessage, ErrorType.InquiryError));
        }

        if (result.Data is null || result.Data.Count == 0)
        {
            return Result.Failure<PostalCodeAddress>(Error.InquiryError("-1", "آدرس کد پستی مورد نظر یافت نشد."));
        }

        AddressByPostCode address = result.Data[0].Result;
        return Result.Success(BuildAddress(postalCode, address));
    }

    private static PostalCodeAddress BuildAddress(string postalCode, AddressByPostCode address)
    {
        string townName = address.LocalityType == "شهر" ? address.LocalityName : string.Empty;
        string localityName = address.LocalityType == "روستا" ? address.LocalityName : string.Empty;
        string locationName = BuildLocationName(address);

        return new PostalCodeAddress
        {
            PostalCode = postalCode,
            ProvinceName = address.Province,
            CityName = address.TownShip,
            TownName = townName,
            DistrictName = address.Zone,
            LocalityName = localityName,
            VillageName = address.Village,
            SubLocality = address.SubLocality,
            Street = address.Street,
            Street2 = address.Street2,
            HouseNumber = address.HouseNumber > 0 ? address.HouseNumber.ToString() : string.Empty,
            BuildingName = address.BuildingName,
            Description = address.Description,
            Floor = address.Floor,
            SideFloor = address.SideFloor,
            LocationName = locationName
        };
    }

    private static string BuildLocationName(AddressByPostCode address)
    {
        var sb = new StringBuilder();
        if (!string.IsNullOrEmpty(address.Province))
        {
            sb.Append("استان ").Append(address.Province).Append(", ");
        }

        if (!string.IsNullOrEmpty(address.TownShip))
        {
            sb.Append("شهرستان ").Append(address.TownShip).Append(", ");
        }

        if (!string.IsNullOrEmpty(address.Zone))
        {
            sb.Append("بخش ").Append(address.Zone).Append(", ");
        }

        if (!string.IsNullOrEmpty(address.LocalityName))
        {
            sb.Append(address.LocalityName).Append(", ");
        }

        if (!string.IsNullOrEmpty(address.SubLocality))
        {
            sb.Append(address.SubLocality).Append(", ");
        }

        if (!string.IsNullOrEmpty(address.Street))
        {
            sb.Append(address.Street).Append(", ");
        }

        if (!string.IsNullOrEmpty(address.Street2))
        {
            sb.Append(address.Street2).Append(", ");
        }

        if (address.HouseNumber > 0)
        {
            sb.Append("پلاک ").Append(address.HouseNumber).Append(", ");
        }

        if (!string.IsNullOrEmpty(address.Floor))
        {
            sb.Append("طبقه ").Append(address.Floor).Append(", ");
        }

        return sb.ToString().TrimEnd(',', ' ');
    }

    private HttpClient CreateClient()
    {
        PostalCodeOptions options = optionsMonitor.CurrentValue;
        HttpClient client = httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(options.GsbEndpoint);
        string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{options.GsbUsername}:{options.GsbPassword}"));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
        return client;
    }
}
