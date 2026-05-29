using System.Net;
using System.Text;
using Flurl;
using Flurl.Http;
using Kama.Domain;
using Kama.ExternalService.Module.PostalCode.Shared;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.Shared;

internal sealed class PostalCodeApiManagementService(
    IOptionsMonitor<PostalCodeOptions> optionsMonitor,
    ILogger<PostalCodeApiManagementService> logger) : IPostalCodeService
{
    private const string TokenPath = "/gateway/ctx/gw/postir/GNAF/1.0/tokenGNAF";
    private const string AddressPath = "/gateway/ctx/gw/postir/GNAF/1.0/AddressByPostcode";
    private const string AccuratePath = "/gateway/ctx/gw/postir/GNAF/1.0/AccuratePosition";
    private const string AddressStringPath = "/gateway/ctx/gw/postir/GNAF/1.0/AddressStringByPostcode";
    private const string ErrorMessage = "مشکلی در استعلام آدرس کد پستی وجود دارد، لطفا با راهبر سامانه تماس بگیرید.";

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            PostalCodeOptions options = optionsMonitor.CurrentValue;
            IFlurlResponse response = await options.ApiManagementHost
                .AppendPathSegment(TokenPath)
                .WithHeader("bundle-id", options.ApiManagementBundleId)
                .WithHeader("USER_KEY", options.ApiManagementUserKey)
                .PostJsonAsync(new
                {
                    username = string.Empty,
                    password = string.Empty,
                    grant_type = "password"
                }, cancellationToken: cancellationToken);

            return response.StatusCode == 200
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(PostalCodeApiManagementService));
            return HealthCheckResult.Unhealthy();
        }
    }

    public async Task<Result<PostalCodeAddress>> GetAddressByPostalCodeAsync(
        string postalCode,
        CancellationToken cancellationToken)
    {
        try
        {
            PostalCodeOptions options = optionsMonitor.CurrentValue;

            string? token = await GetTokenAsync(options, cancellationToken);
            if (string.IsNullOrEmpty(token))
            {
                return Result.Failure<PostalCodeAddress>(new Error("-1", "خطا در دریافت توکن سرویس کد پستی.", ErrorType.InquiryError));
            }

            IFlurlResponse response = await options.ApiManagementHost
                .AppendPathSegment(AddressPath)
                .WithHeader("X_Authorization", $"Bearer {token}")
                .WithHeader("bundle-id", options.ApiManagementBundleId)
                .WithHeader("USER_KEY", options.ApiManagementUserKey)
                .PostJsonAsync(new PostCodeBatchRequest
                {
                    ClientBatchID = 20002,
                    PostCodes = [new PostCodeRequestItem { ClientRowID = 1, PostCode = postalCode }]
                }, cancellationToken: cancellationToken);

            ApiGatewayResponse<AddressByPostCodeResponse>? result = await response.GetJsonAsync<ApiGatewayResponse<AddressByPostCodeResponse>>();

            return MapToAddress(result?.Result?.Data, postalCode);
        }
        catch (FlurlHttpException ex)
        {
            string code = (ex.StatusCode is null ? (int)HttpStatusCode.NoContent : ex.StatusCode!).ToString();
            logger.LogError(ex, nameof(PostalCodeApiManagementService));
            return Result.Failure<PostalCodeAddress>(new Error(code!, ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(PostalCodeApiManagementService));
            return Result.Failure<PostalCodeAddress>(new Error("-1", ErrorMessage, ErrorType.Failure));
        }
    }

    public async Task<Result<PostalCodePosition>> GetAccuratePositionAsync(
        string postalCode,
        CancellationToken cancellationToken)
    {
        try
        {
            PostalCodeOptions options = optionsMonitor.CurrentValue;

            string? token = await GetTokenAsync(options, cancellationToken);
            if (string.IsNullOrEmpty(token))
            {
                return Result.Failure<PostalCodePosition>(new Error("-1", "خطا در دریافت توکن سرویس کد پستی.", ErrorType.InquiryError));
            }

            IFlurlResponse response = await options.ApiManagementHost
                .AppendPathSegment(AccuratePath)
                .WithHeader("X_Authorization", $"Bearer {token}")
                .WithHeader("bundle-id", options.ApiManagementBundleId)
                .WithHeader("USER_KEY", options.ApiManagementUserKey)
                .PostJsonAsync(new PostCodeBatchRequest
                {
                    ClientBatchID = 29951,
                    PostCodes = [new PostCodeRequestItem { ClientRowID = 1, PostCode = postalCode }]
                }, cancellationToken: cancellationToken);

            ApiGatewayResponse<AccuratePositionResponse>? result = await response.GetJsonAsync<ApiGatewayResponse<AccuratePositionResponse>>();

            AccuratePositionResponse? data = result?.Result?.Data;
            if (data is null || data.ResCode != 0 || data.Data is null || data.Data.Count == 0)
            {
                return Result.Failure<PostalCodePosition>(Error.InquiryError("-1", "موقعیت کد پستی مورد نظر یافت نشد."));
            }

            AccuratePosition pos = data.Data[0].Result;
            return Result.Success(new PostalCodePosition(postalCode, pos.Lat, pos.Lon));
        }
        catch (FlurlHttpException ex)
        {
            string code = (ex.StatusCode is null ? (int)HttpStatusCode.NoContent : ex.StatusCode!).ToString();
            logger.LogError(ex, nameof(PostalCodeApiManagementService));
            return Result.Failure<PostalCodePosition>(new Error(code!, ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(PostalCodeApiManagementService));
            return Result.Failure<PostalCodePosition>(new Error("-1", ErrorMessage, ErrorType.Failure));
        }
    }

    public async Task<Result<PostalCodeAddressString>> GetAddressStringByPostCodeAsync(
        string postalCode,
        CancellationToken cancellationToken)
    {
        try
        {
            PostalCodeOptions options = optionsMonitor.CurrentValue;

            string? token = await GetTokenAsync(options, cancellationToken);
            if (string.IsNullOrEmpty(token))
            {
                return Result.Failure<PostalCodeAddressString>(new Error("-1", "خطا در دریافت توکن سرویس کد پستی.", ErrorType.InquiryError));
            }

            IFlurlResponse response = await options.ApiManagementHost
                .AppendPathSegment(AddressStringPath)
                .WithHeader("X_Authorization", $"Bearer {token}")
                .WithHeader("bundle-id", options.ApiManagementBundleId)
                .WithHeader("USER_KEY", options.ApiManagementUserKey)
                .PostJsonAsync(new PostCodeBatchRequest
                {
                    ClientBatchID = 20002,
                    PostCodes = [new PostCodeRequestItem { ClientRowID = 1, PostCode = postalCode }]
                }, cancellationToken: cancellationToken);

            ApiGatewayResponse<AddressStringByPostcodeResponse>? result = await response.GetJsonAsync<ApiGatewayResponse<AddressStringByPostcodeResponse>>();

            AddressStringByPostcodeResponse? data = result?.Result?.Data;
            if (data is null || data.ResCode != 0 || data.Data is null || data.Data.Count == 0)
            {
                return Result.Failure<PostalCodeAddressString>(Error.InquiryError("-1", "آدرس کد پستی مورد نظر یافت نشد."));
            }

            return Result.Success(new PostalCodeAddressString(postalCode, data.Data[0].Result.Value));
        }
        catch (FlurlHttpException ex)
        {
            string code = (ex.StatusCode is null ? (int)HttpStatusCode.NoContent : ex.StatusCode!).ToString();
            logger.LogError(ex, nameof(PostalCodeApiManagementService));
            return Result.Failure<PostalCodeAddressString>(new Error(code!, ErrorMessage, ErrorType.InquiryError));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, nameof(PostalCodeApiManagementService));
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

    private async Task<string?> GetTokenAsync(PostalCodeOptions options, CancellationToken cancellationToken)
    {
        try
        {
            IFlurlResponse tokenResponse = await options.ApiManagementHost
                .AppendPathSegment(TokenPath)
                .WithHeader("bundle-id", options.ApiManagementBundleId)
                .WithHeader("USER_KEY", options.ApiManagementUserKey)
                .PostJsonAsync(new
                {
                    username = options.ApiManagementUsername,
                    password = options.ApiManagementPassword,
                    grant_type = "password"
                }, cancellationToken: cancellationToken);

            ApiGatewayResponse<GnafTokenResponse>? tokenResult = await tokenResponse.GetJsonAsync<ApiGatewayResponse<GnafTokenResponse>>();
            return tokenResult?.Result?.Data?.AccessToken;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "PostalCodeApiManagementService.GetTokenAsync");
            return null;
        }
    }

    private Result<PostalCodeAddress> MapToAddress(AddressByPostCodeResponse? result, string postalCode)
    {
        if (result is null)
        {
            return Result.Failure<PostalCodeAddress>(new Error("-1", ErrorMessage, ErrorType.InquiryError));
        }

        if (result.ResCode != 0)
        {
            logger.LogError("PostalCode ApiManagement error: ResCode={ResCode}, ResMsg={ResMsg}", result.ResCode, result.ResMsg);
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
}
