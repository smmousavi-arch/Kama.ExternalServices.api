namespace Kama.ExternalService.Module.PostalCode.Shared;

internal static class EndpointUrls
{
    internal const string GetAddressByPostalCode = "/api/v1/postal-code/{postalCode}/address";
    internal const string ValidatePostalCodeFormat = "/api/v1/postal-code/{postalCode}/validate-format";
    internal const string ValidatePostalCodes = "/api/v1/postal-code/validate";
    internal const string GetAccuratePosition = "/api/v1/postal-code/{postalCode}/position";
    internal const string GetAddressStringByPostCode = "/api/v1/postal-code/{postalCode}/address-string";
}
